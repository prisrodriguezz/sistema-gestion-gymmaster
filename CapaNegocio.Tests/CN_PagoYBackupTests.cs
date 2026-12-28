using CapaEntidad;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace CapaNegocio.Tests
{
    [TestClass]
    public class CN_PagoYBackupTests
    {
        [TestMethod]
        public void ProcesarPago_DevuelveMenosUnoSiPagoEsNulo()
        {
            var cn = new CN_Pago();

            int resultado = cn.ProcesarPago(null, new List<PagoDetalle> { new PagoDetalle() });

            Assert.AreEqual(-1, resultado);
        }

        [TestMethod]
        public void ProcesarPago_DevuelveMenosUnoSiDetallesEstanVacios()
        {
            var cn = new CN_Pago();

            int resultado = cn.ProcesarPago(new Pago(), new List<PagoDetalle>());

            Assert.AreEqual(-1, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GenerarBackup_LanzaExcepcionSiCarpetaNoExiste()
        {
            var cn = new CN_Backup();
            cn.GenerarBackup("GymMaster", @"C:\RutaInexistente_GymMaster_Tests_12345");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RestaurarBackup_LanzaExcepcionSiArchivoNoExiste()
        {
            var cn = new CN_Backup();
            cn.RestaurarBackup("GymMaster", @"C:\RutaInexistente_GymMaster_Tests_12345\backup.bak");
        }
    }
}
