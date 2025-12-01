using BancaEnLinea.Services;
using BancaEnLinea.Models;

namespace BancaEnLinea.UnitTest
{
    [TestClass]
    public class AuthServiceUnitTests
    {
        private bool resultadoEsperado;
        private bool resultadoObtenido;
        private InMemoryStore store;
        private AuthService authService;

        [TestMethod]
        [TestCategory("Login válido redirecciona a Dashboard")]
        public void Login_CredencialesValidas_RetornaUsuario()
        {
            store = new InMemoryStore();
            authService = new AuthService(store);
            resultadoEsperado = true;
            var usuario = authService.Login("alumno1", "P@ssw0rd!");
            resultadoObtenido = (usuario != null);
            Assert.AreEqual(resultadoEsperado, resultadoObtenido);

            if (resultadoObtenido)
            {
                Assert.AreEqual("alumno1", usuario.Username);
                Assert.AreEqual("Alumno Demo", usuario.FullName);
            }
        }

        [TestMethod]
        [TestCategory("Login con credenciales inválidas")]
        public void Login_CredencialesInvalidas_RetornaNull()
        {
            store = new InMemoryStore();
            authService = new AuthService(store);
            resultadoEsperado = false;
            var usuario = authService.Login("usuarioInvalido", "passwordIncorrecto");
            resultadoObtenido = (usuario != null);

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
        }
    }
}