using BancaEnLinea.Services;
using BancaEnLinea.Models;
using System.Linq;

namespace BancaEnLinea.UnitTest
{
    [TestClass]
    public class HistorialServiceUnitTests
    {
        private bool resultadoEsperado;
        private bool resultadoObtenido;
        private InMemoryStore store;
        private HistorialService historialService;

        [TestMethod]
        [TestCategory("Filtrar por rango retorna solo movimientos en rango")]
        public void FiltrarPorRango_RetornaSoloEnRango()
        {
            store = new InMemoryStore();
            historialService = new HistorialService(store);
            store.Movimientos.Add(new Movimiento
            {
                OwnerUsername = "alumno1",
                Fecha = DateTime.UtcNow.AddDays(-5),
                Tipo = "Transferencia",
                Descripcion = "Test 1",
                Monto = 100m
            });
            store.Movimientos.Add(new Movimiento
            {
                OwnerUsername = "alumno1",
                Fecha = DateTime.UtcNow.AddDays(-2),
                Tipo = "Pago",
                Descripcion = "Test 2",
                Monto = 200m
            });
            var desde = DateTime.UtcNow.AddDays(-3);
            var hasta = DateTime.UtcNow;
            int cantidadEsperada = 1;
            var resultado = historialService.Filtrar("alumno1", desde, hasta, null).ToList();
            resultadoObtenido = (resultado.Count == cantidadEsperada);
            resultadoEsperado = true;

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            foreach (var movimiento in resultado)
            {
                Assert.IsTrue(movimiento.Fecha >= desde);
                Assert.IsTrue(movimiento.Fecha <= hasta);
            }
        }

        [TestMethod]
        [TestCategory("Filtrar por tipo retorna solo del tipo especificado")]
        public void FiltrarPorTipo_RetornaSoloDelTipo()
        {
            store = new InMemoryStore();
            historialService = new HistorialService(store);
            store.Movimientos.Add(new Movimiento
            {
                OwnerUsername = "alumno1",
                Tipo = "Transferencia",
                Descripcion = "Test 1",
                Monto = 100m
            });
            store.Movimientos.Add(new Movimiento
            {
                OwnerUsername = "alumno1",
                Tipo = "Pago",
                Descripcion = "Test 2",
                Monto = 200m
            });
            string tipoEsperado = "Transferencia";
            resultadoEsperado = true;
            var resultado = historialService.Filtrar("alumno1", null, null, tipoEsperado).ToList();
            resultadoObtenido = (resultado.Count > 0);

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            foreach (var movimiento in resultado)
            {
                Assert.AreEqual(tipoEsperado, movimiento.Tipo);
            }
        }

        [TestMethod]
        [TestCategory("Exportar genera archivo no vacío")]
        public void Exportar_GeneraArchivoNoVacio()
        {
            store = new InMemoryStore();
            historialService = new HistorialService(store);
            store.Movimientos.Add(new Movimiento
            {
                OwnerUsername = "alumno1",
                Tipo = "Transferencia",
                Descripcion = "Test",
                Monto = 100m
            });
            var items = historialService.Filtrar("alumno1", null, null, null);
            resultadoEsperado = true;
            var resultado = historialService.ExportarCsv(items);
            resultadoObtenido = (resultado.data != null && resultado.data.Length > 0);

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsTrue(resultado.fileName.StartsWith("historial_"));
            Assert.IsTrue(resultado.fileName.EndsWith(".csv"));
        }
    }
}