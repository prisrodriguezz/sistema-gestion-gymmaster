using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace CapaDatos
{
    public class CD_Backup
    {
        private string ConstruirCadenaConexion(string initialCatalog = null)
        {
            var builder = new SqlConnectionStringBuilder(Conexion.cadena);
            if (!string.IsNullOrWhiteSpace(initialCatalog))
            {
                builder.InitialCatalog = initialCatalog;
            }
            return builder.ConnectionString;
        }

        private string ValidarNombreBaseDatos(SqlConnection connection, string nombreBaseDatos)
        {
            const string query = "SELECT name FROM sys.databases WHERE name = @nombreBaseDatos";
            using (var cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@nombreBaseDatos", nombreBaseDatos);
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException("La base de datos seleccionada no existe en el servidor.");
                }
                return new SqlCommandBuilder().QuoteIdentifier(result.ToString());
            }
        }

        public List<string> ListarBasesDatosGym()
        {
            var bases = new List<string>();
            using (var connection = new SqlConnection(ConstruirCadenaConexion()))
            {
                connection.Open();
                const string query = "SELECT name FROM sys.databases WHERE name LIKE '%Gym%'";
                using (var command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bases.Add(reader["name"].ToString());
                    }
                }
            }
            return bases;
        }

        public void ProbarConexion()
        {
            using (var connection = new SqlConnection(ConstruirCadenaConexion()))
            {
                connection.Open();
            }
        }

        public DateTime? ObtenerFechaUltimoBackup(string nombreBaseDatos)
        {
            using (var connection = new SqlConnection(ConstruirCadenaConexion("msdb")))
            {
                connection.Open();
                const string query = @"
                    SELECT TOP 1 backup_finish_date
                    FROM msdb.dbo.backupset
                    WHERE database_name = @nombreBaseDatos
                    ORDER BY backup_finish_date DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombreBaseDatos", nombreBaseDatos);
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return (DateTime)result;
                    }
                }
            }
            return null;
        }

        public string GenerarBackup(string nombreBaseDatos, string rutaCarpeta)
        {
            string archivoBackup = Path.Combine(rutaCarpeta, $"{nombreBaseDatos}_backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

            using (var connection = new SqlConnection(ConstruirCadenaConexion()))
            {
                connection.Open();
                string dbIdentificador = ValidarNombreBaseDatos(connection, nombreBaseDatos);
                string query = $"BACKUP DATABASE {dbIdentificador} TO DISK = @rutaArchivo";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@rutaArchivo", archivoBackup);
                    command.ExecuteNonQuery();
                }
            }

            return archivoBackup;
        }

        public void RestaurarBackup(string nombreBaseDatos, string rutaArchivo)
        {
            using (var connection = new SqlConnection(ConstruirCadenaConexion("master")))
            {
                connection.Open();
                string dbIdentificador = ValidarNombreBaseDatos(connection, nombreBaseDatos);

                const string killConnectionsQuery = @"
                    DECLARE @kill varchar(8000) = '';
                    SELECT @kill = @kill + 'KILL ' + CONVERT(varchar(5), session_id) + ';'
                    FROM sys.dm_exec_sessions
                    WHERE database_id = DB_ID(@nombreBaseDatos);
                    EXEC(@kill);";

                using (var command = new SqlCommand(killConnectionsQuery, connection))
                {
                    command.Parameters.AddWithValue("@nombreBaseDatos", nombreBaseDatos);
                    command.ExecuteNonQuery();
                }

                string setSingleUserQuery = $"ALTER DATABASE {dbIdentificador} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";
                using (var command = new SqlCommand(setSingleUserQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                try
                {
                    string dataPath = null;
                    string logPath = null;
                    const string pathQuery = "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(500)), CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(500));";
                    using (var pathCmd = new SqlCommand(pathQuery, connection))
                    using (var reader = pathCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dataPath = reader[0]?.ToString();
                            logPath = reader[1]?.ToString();
                        }
                    }

                    var archivosLogicos = new List<(string LogicalName, string FileType)>();
                    using (var fileListCmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @rutaArchivo", connection))
                    {
                        fileListCmd.Parameters.AddWithValue("@rutaArchivo", rutaArchivo);
                        using (var reader = fileListCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                archivosLogicos.Add((reader["LogicalName"].ToString(), reader["Type"].ToString()));
                            }
                        }
                    }

                    using (var command = new SqlCommand())
                    {
                        command.Connection = connection;
                        command.Parameters.AddWithValue("@rutaArchivo", rutaArchivo);

                        var moveClauses = new List<string>();
                        int index = 0;
                        foreach (var archivo in archivosLogicos)
                        {
                            bool esLog = string.Equals(archivo.FileType, "L", StringComparison.OrdinalIgnoreCase);
                            string baseDir = esLog ? logPath : dataPath;
                            string extension = esLog ? "_log.ldf" : ".mdf";
                            string sufijo = index > 1 ? $"_{index}" : string.Empty;
                            string destino = Path.Combine(baseDir, $"{nombreBaseDatos}{sufijo}{extension}");

                            string paramLogical = $"@logical{index}";
                            string paramTarget = $"@target{index}";
                            command.Parameters.AddWithValue(paramLogical, archivo.LogicalName);
                            command.Parameters.AddWithValue(paramTarget, destino);
                            moveClauses.Add($"MOVE {paramLogical} TO {paramTarget}");
                            index++;
                        }

                        string moveSql = moveClauses.Count > 0 ? ", " + string.Join(", ", moveClauses) : string.Empty;
                        command.CommandText = $"RESTORE DATABASE {dbIdentificador} FROM DISK = @rutaArchivo WITH REPLACE{moveSql};";
                        command.ExecuteNonQuery();
                    }
                }
                finally
                {
                    string setMultiUserQuery = $"ALTER DATABASE {dbIdentificador} SET MULTI_USER;";
                    using (var command = new SqlCommand(setMultiUserQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
