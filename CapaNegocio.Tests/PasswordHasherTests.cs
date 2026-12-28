using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CapaNegocio.Tests
{
    [TestClass]
    public class PasswordHasherTests
    {
        [TestMethod]
        public void Hash_GeneraFormatoPBKDF2ConSaltUnico()
        {
            string hash1 = PasswordHasher.Hash("ClaveSegura123");
            string hash2 = PasswordHasher.Hash("ClaveSegura123");

            Assert.IsTrue(PasswordHasher.IsHashed(hash1));
            Assert.IsTrue(PasswordHasher.IsHashed(hash2));
            Assert.AreNotEqual(hash1, hash2);
        }

        [TestMethod]
        public void Verify_DevuelveTrueParaPasswordCorrectaYFalseParaIncorrecta()
        {
            string hash = PasswordHasher.Hash("MiClave2024!");

            Assert.IsTrue(PasswordHasher.Verify("MiClave2024!", hash));
            Assert.IsFalse(PasswordHasher.Verify("OtraClave", hash));
        }

        [TestMethod]
        public void Verify_MantieneCompatibilidadConTextoPlanoLegado()
        {
            Assert.IsTrue(PasswordHasher.Verify("propietario", "propietario"));
            Assert.IsFalse(PasswordHasher.Verify("incorrecta", "propietario"));
        }
    }
}
