using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class HistorialTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string BaseUrl = "https://localhost:61156";
        private bool resultadoEsperado;
        private bool resultadoObtenido;

        [TestInitialize]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--start-maximized");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            RealizarLogin();
            CrearMovimientoDePrueba();
        }

        private void RealizarLogin()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/Account/Login");

            var usernameField = wait.Until(d => d.FindElement(By.Name("username")));
            var passwordField = driver.FindElement(By.Name("password"));
            var submitButton = driver.FindElement(By.CssSelector("button[type='submit']"));

            usernameField.SendKeys("alumno1");
            passwordField.SendKeys("P@ssw0rd!");
            submitButton.Click();

            wait.Until(d => d.Url.Contains("/Dashboard"));
        }

        private void CrearMovimientoDePrueba()
        {
            // Crear una transferencia para tener datos en el historial
            driver.Navigate().GoToUrl($"{BaseUrl}/Transferencias/Create");

            var cuentaOrigenSelect = new SelectElement(wait.Until(d => d.FindElement(By.Name("cuentaOrigenId"))));
            var cuentaDestinoSelect = new SelectElement(driver.FindElement(By.Name("cuentaDestinoId")));
            var montoField = driver.FindElement(By.Name("monto"));
            var btnTransferir = driver.FindElement(By.CssSelector("button[type='submit']"));

            cuentaOrigenSelect.SelectByIndex(0);
            cuentaDestinoSelect.SelectByIndex(1);
            montoField.SendKeys("5000");
            btnTransferir.Click();

            wait.Until(d => d.Url.Contains("/Accounts/Overview"));
        }

        [TestMethod]
        [TestCategory("Historial - filtros y verificación de filas")]
        public void Historial_FiltrarPorTipo_MuestraSoloCoincidencias()
        {
            // Arrange
            resultadoEsperado = true;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Historial");

            var tipoSelect = new SelectElement(wait.Until(d => d.FindElement(By.Name("tipo"))));
            tipoSelect.SelectByText("Transferencia");

            var btnFiltrar = driver.FindElement(By.CssSelector("button.btn-primary"));
            btnFiltrar.Click();

            wait.Until(d => d.Url.Contains("/Historial?"));

            // Assert
            var tableRows = driver.FindElements(By.CssSelector("table tbody tr"));
            resultadoObtenido = tableRows.Count > 0;

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsTrue(tableRows.Count > 0, "Debe haber al menos un movimiento");

            // Verificar que todas las filas son del tipo seleccionado
            foreach (var row in tableRows)
            {
                var cells = row.FindElements(By.TagName("td"));
                if (cells.Count >= 2)
                {
                    Assert.IsTrue(cells[1].Text.Contains("Transferencia"),
                        "Todas las filas deben ser de tipo Transferencia");
                }
            }

            TakeScreenshot("test07_historial_filtrado");
        }

        private void TakeScreenshot(string fileName)
        {
            try
            {
                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                var directory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
                Directory.CreateDirectory(directory);
                var filePath = Path.Combine(directory, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                screenshot.SaveAsFile(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar screenshot: {ex.Message}");
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}