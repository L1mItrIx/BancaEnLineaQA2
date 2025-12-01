using BancaEnLinea.Services;
using BancaEnLinea.Models;

namespace BancaEnLinea.UnitTest
{
        [TestClass]
        public class BeneficiariosServiceUnitTests
        {
            private bool resultadoEsperado;
            private bool resultadoObtenido;
            private InMemoryStore store;
            private BeneficiariosService service;

            [TestMethod]
            [TestCategory("Crear beneficiario con formato de cuenta inválido lanza validación")]
            public void Crear_FormatoCuentaInvalido_LanzaValidacion()
            {
                store = new InMemoryStore();
                service = new BeneficiariosService(store);
                resultadoEsperado = false;
                var resultado = service.Create("alumno1", "Test", "Banco X", "123");
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual("Cuenta inválida", resultado.error);
            }

            [TestMethod]
            [TestCategory("Crear beneficiario con formato válido")]
            public void Crear_FormatoCuentaValido_EsExitoso()
            {
                store = new InMemoryStore();
                service = new BeneficiariosService(store);
                resultadoEsperado = true;
                var resultado = service.Create("alumno1", "Juan Pérez", "Banco Nacional", "12345678901234");
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.IsNotNull(resultado.saved);
                Assert.AreEqual("Juan Pérez", resultado.saved.Alias);
            }

            [TestMethod]
            [TestCategory("Eliminar beneficiario que no existe no afecta la lista")]
            public void Eliminar_BeneficiarioNoExiste_NoAfectaLista()
            {
                store = new InMemoryStore();
                service = new BeneficiariosService(store);
                int cantidadInicial = store.Beneficiarios.Count;
                resultadoEsperado = false;
                var resultado = service.Delete("id_inexistente", "alumno1");
                resultadoObtenido = resultado.ok;
                int cantidadFinal = store.Beneficiarios.Count;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual(cantidadInicial, cantidadFinal);
            }
        }
    }

