using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_usuario
    {
        private CD_usuario objcd_usuario = new CD_usuario();

        public List<Usuario> Listar() {
            return objcd_usuario.Listar();
        }


        private bool ValidarUsuario(Usuario obj, out string mensaje)
        {
            mensaje = string.Empty;

            if (obj == null ||
                string.IsNullOrWhiteSpace(obj.nombre) ||
                string.IsNullOrWhiteSpace(obj.apellido) ||
                string.IsNullOrWhiteSpace(obj.email) ||
                string.IsNullOrWhiteSpace(obj.contraseña) ||
                string.IsNullOrWhiteSpace(obj.dni) ||
                string.IsNullOrWhiteSpace(obj.telefono))
            {
                mensaje = "Todos los campos son obligatorios.";
                return false;
            }

            if (!Regex.IsMatch(obj.email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensaje = "El formato del Email no es válido.";
                return false;
            }

            if (obj.contraseña.Length < 8)
            {
                mensaje = "La contraseña debe tener al menos 8 caracteres.";
                return false;
            }

            if (obj.dni.Length != 8)
            {
                mensaje = "El DNI debe tener exactamente 8 caracteres.";
                return false;
            }

            if (obj.telefono.Length < 7 || obj.telefono.Length > 15)
            {
                mensaje = "El número de teléfono debe tener entre 7 y 15 dígitos.";
                return false;
            }

            return true;
        }

        public int Registrar(Usuario obj, out string mensaje)
        {
            if (!ValidarUsuario(obj, out mensaje))
            {
                return 0;
            }

            if (!PasswordHasher.IsHashed(obj.contraseña))
            {
                obj.contraseña = PasswordHasher.Hash(obj.contraseña);
            }

            return objcd_usuario.Registrar(obj, out mensaje);
        }

        public bool Editar(Usuario obj, out string mensaje)
        {
            if (!ValidarUsuario(obj, out mensaje))
            {
                return false;
            }

            if (!PasswordHasher.IsHashed(obj.contraseña))
            {
                obj.contraseña = PasswordHasher.Hash(obj.contraseña);
            }

            return objcd_usuario.Editar(obj, out mensaje);
        }
        


        public bool Eliminar(Usuario obj, out string mensaje)
        {
            return objcd_usuario.Eliminar(obj, out mensaje);
        }


        public bool Restaurar(Usuario obj, out string mensaje)
        {
            return objcd_usuario.Restaurar(obj, out mensaje);
        }


        public Usuario ObtenerUsuarioPorId(int idUsuario, out string mensaje)
        {
            mensaje = string.Empty;
            Usuario usuario = null;

            try
            {
                // Aquí se llama al método correspondiente en la capa de datos
                usuario = objcd_usuario.ObtenerUsuarioPorId(idUsuario, out mensaje);
            }
            catch (Exception ex)
            {
                mensaje = ex.Message; // Captura el mensaje de error
            }

            return usuario;
        }

        public Usuario Autenticar(string dni, string contraseña, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(dni) || string.IsNullOrWhiteSpace(contraseña))
            {
                mensaje = "Debe ingresar DNI y contraseña.";
                return null;
            }

            try
            {
                Usuario usuario = objcd_usuario.ObtenerPorDniParaAutenticacion(dni.Trim());
                if (usuario == null || !PasswordHasher.Verify(contraseña, usuario.contraseña))
                {
                    mensaje = "Los datos ingresados son incorrectos o el usuario no existe.";
                    return null;
                }

                if (!usuario.estado)
                {
                    mensaje = "El usuario está inactivo.";
                    return usuario;
                }

                // No exponer el hash hacia la capa de presentación
                usuario.contraseña = string.Empty;
                return usuario;
            }
            catch (Exception ex)
            {
                mensaje = "Error al intentar autenticar el usuario: " + ex.Message;
                return null;
            }
        }
    }
}
