using BancaEnLinea.Services;
using BancaEnLinea.Models;

namespace BancaEnLinea.UnitTest
{
        [TestClass]
        public class TransferenciasServiceUnitTests
        {
            private bool resultadoEsperado;
            private bool resultadoObtenido;
            private InMemoryStore store;
            private AccountsService accountsService;
            private TransferenciasService txService;

            [TestMethod]
            [TestCategory("Validar fondos - Monto mayor que saldo genera error")]
            public void ValidarFondos_MontoMayorSaldo_Error()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                txService = new TransferenciasService(store, accountsService);
                var cuentas = accountsService.GetAccountsFor("alumno1").ToList();
                var origenId = cuentas[0].Id;
                var destinoId = cuentas[1].Id;
                resultadoEsperado = false;
                var resultado = txService.Ejecutar("alumno1", origenId, destinoId, 600000m);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual("Fondos insuficientes", resultado.error);
            }

            [TestMethod]
            [TestCategory("Límite diario excedido genera error")]
            public void LimiteDiario_Excedido_Error()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                txService = new TransferenciasService(store, accountsService);
                var cuentas = accountsService.GetAccountsFor("alumno1").ToList();
                var origenId = cuentas[0].Id;
                var destinoId = cuentas[1].Id;
                resultadoEsperado = false;
                txService.Ejecutar("alumno1", origenId, destinoId, 150000m);
                var resultado = txService.Ejecutar("alumno1", origenId, destinoId, 100000m);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual("Límite diario excedido", resultado.error);
            }

            [TestMethod]
            [TestCategory("Ejecución de transferencia actualiza saldos en memoria")]
            public void Ejecucion_ActualizaSaldosEnMemoria()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                txService = new TransferenciasService(store, accountsService);
                var cuentas = accountsService.GetAccountsFor("alumno1").ToList();
                var origen = cuentas[0];
                var destino = cuentas[1];
                decimal saldoOrigenInicial = origen.Balance;
                decimal saldoDestinoInicial = destino.Balance;
                decimal montoTransferir = 50000m;
                resultadoEsperado = true;
                var resultado = txService.Ejecutar("alumno1", origen.Id, destino.Id, montoTransferir);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual(saldoOrigenInicial - montoTransferir, origen.Balance);
                Assert.AreEqual(saldoDestinoInicial + montoTransferir, destino.Balance);
            }

            [TestMethod]
            [TestCategory("Monto cero o inválido es rechazado")]
            public void MontoCeroOInvalido_Rechazo()
            {
                store = new InMemoryStore();
                accountsService = new AccountsService(store);
                txService = new TransferenciasService(store, accountsService);
                var cuentas = accountsService.GetAccountsFor("alumno1").ToList();
                resultadoEsperado = false;
                var resultado = txService.Ejecutar("alumno1", cuentas[0].Id, cuentas[1].Id, 0m);
                resultadoObtenido = resultado.ok;

                Assert.AreEqual(resultadoEsperado, resultadoObtenido);
                Assert.AreEqual("Monto inválido", resultado.error);
            }
        }
    
}
