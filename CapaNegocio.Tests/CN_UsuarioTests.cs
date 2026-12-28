using CapaEntidad;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CapaNegocio.Tests
{
    [TestClass]
    public class CN_UsuarioTests
    {
        private Usuario CrearUsuarioValido()
        {
            return new Usuario
            {
                id_usuario = 1,
                id_rol = new Rol { id_rol = 2, descripcion = "Administrador" },
                nombre = "Juan",
                apellido = "Perez",
                email = "juan.perez@gymmaster.com",
                contraseña = "Password123",
                dni = "12345678",
                telefono = "3794123456",
                fecha_nacimiento = "1995-05-10",
                estado = true
            };
        }

        [TestMethod]
        public void Registrar_RechazaCamposObligatoriosVacios()
        {
            var cn = new CN_usuario();
            Usuario usuario = CrearUsuarioValido();
            usuario.nombre = "   ";

            int resultado = cn.Registrar(usuario, out string mensaje);

            Assert.AreEqual(0, resultado);
            Assert.AreEqual("Todos los campos son obligatorios.", mensaje);
        }

        [TestMethod]
        public void Registrar_RechazaEmailInvalido()
        {
            var cn = new CN_usuario();
            Usuario usuario = CrearUsuarioValido();
            usuario.email = "correo-invalido";

            int resultado = cn.Registrar(usuario, out string mensaje);

            Assert.AreEqual(0, resultado);
            Assert.AreEqual("El formato del Email no es válido.", mensaje);
        }

        [TestMethod]
        public void Editar_RechazaPasswordCorta()
        {
            var cn = new CN_usuario();
            Usuario usuario = CrearUsuarioValido();
            usuario.contraseña = "1234567";

            bool resultado = cn.Editar(usuario, out string mensaje);

            Assert.IsFalse(resultado);
            Assert.AreEqual("La contraseña debe tener al menos 8 caracteres.", mensaje);
        }

        [TestMethod]
        public void Editar_RechazaDniConLongitudDistintaDeOcho()
        {
            var cn = new CN_usuario();
            Usuario usuario = CrearUsuarioValido();
            usuario.dni = "12345";

            bool resultado = cn.Editar(usuario, out string mensaje);

            Assert.IsFalse(resultado);
            Assert.AreEqual("El DNI debe tener exactamente 8 caracteres.", mensaje);
        }

        [TestMethod]
        public void Autenticar_RechazaCredencialesVaciasSinConsultarBD()
        {
            var cn = new CN_usuario();

            Usuario usuario = cn.Autenticar("", "12345678", out string mensaje);

            Assert.IsNull(usuario);
            Assert.AreEqual("Debe ingresar DNI y contraseña.", mensaje);
        }
    }
}
