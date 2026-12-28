using CapaDatos;
using System;
using System.Collections.Generic;
using System.IO;

namespace CapaNegocio
{
    public class CN_Backup
    {
        private readonly CD_Backup objBackup = new CD_Backup();

        public List<string> ListarBasesDatosGym()
        {
            return objBackup.ListarBasesDatosGym();
        }

        public void ProbarConexion()
        {
            objBackup.ProbarConexion();
        }

        public DateTime? ObtenerFechaUltimoBackup(string nombreBaseDatos)
        {
            if (string.IsNullOrWhiteSpace(nombreBaseDatos))
            {
                return null;
            }
            return objBackup.ObtenerFechaUltimoBackup(nombreBaseDatos);
        }

        public string GenerarBackup(string nombreBaseDatos, string rutaCarpeta)
        {
            if (string.IsNullOrWhiteSpace(nombreBaseDatos))
            {
                throw new ArgumentException("Por favor, selecciona una base de datos.", nameof(nombreBaseDatos));
            }
            if (string.IsNullOrWhiteSpace(rutaCarpeta) || !Directory.Exists(rutaCarpeta))
            {
                throw new ArgumentException("Por favor, selecciona una carpeta de destino válida.", nameof(rutaCarpeta));
            }

            return objBackup.GenerarBackup(nombreBaseDatos, rutaCarpeta);
        }

        public void RestaurarBackup(string nombreBaseDatos, string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(nombreBaseDatos))
            {
                throw new ArgumentException("Por favor, selecciona una base de datos.", nameof(nombreBaseDatos));
            }
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            {
                throw new ArgumentException("Por favor, selecciona un archivo de backup válido para restaurar.", nameof(rutaArchivo));
            }

            objBackup.RestaurarBackup(nombreBaseDatos, rutaArchivo);
        }
    }
}
