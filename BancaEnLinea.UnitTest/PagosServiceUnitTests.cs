using BancaEnLinea.Services;
using BancaEnLinea.Models;

namespace BancaEnLinea.UnitTest
{
        [TestClass]
        public class PagosServiceUnitTests
        {
            private bool resultadoEsperado;
            private bool resultadoObtenido;
            private InMemoryStore store;
            private AccountsService accountsService;
            private PagosService pagosService;

            [TestMethod]
            [TestCategory("Pago válido genera comprobante simulado")]
            public void PagoValido_GeneraComprobanteSimulado()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                pagosService = new PagosService(store, accountsService);
                var cuenta = accountsService.GetAccountsFor("alumno1").First();
                resultadoEsperado = true;
                var resultado = pagosService.Pagar("alumno1", cuenta.Id, "Agua", "REF-12345", 5000m);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.IsNotNull(resultado.pago);
                Assert.IsFalse(string.IsNullOrEmpty(resultado.pago.Id));
                Assert.AreEqual("Agua", resultado.pago.Servicio);
                Assert.AreEqual("REF-12345", resultado.pago.Referencia);
                Assert.AreEqual(5000m, resultado.pago.Monto);
            }

            [TestMethod]
            [TestCategory("Pago con fondos insuficientes es rechazado")]
            public void Pagar_FondosInsuficientes_Rechazo()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                pagosService = new PagosService(store, accountsService);
                var cuenta = accountsService.GetAccountsFor("alumno1").First();
                resultadoEsperado = false;
                var resultado = pagosService.Pagar("alumno1", cuenta.Id, "Luz", "REF-999", 999999999m);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual("Fondos insuficientes", resultado.error);
            }
        }
    
}
