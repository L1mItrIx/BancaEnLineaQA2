using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class ServicioTest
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

        [TestMethod]
        [TestCategory("Pago de servicio y apertura de comprobante")]
        public void PagarServicio_DatosValidos_GeneraComprobante()
        {
            // Arrange
            resultadoEsperado = true;
            string referencia = $"REF-TEST-{DateTime.Now.Ticks}";

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Pagos/Create");

            var cuentaSelect = new SelectElement(wait.Until(d => d.FindElement(By.Name("cuentaOrigenId"))));
            var servicioField = driver.FindElement(By.Name("servicio"));
            var referenciaField = driver.FindElement(By.Name("referencia"));
            var montoField = driver.FindElement(By.Name("monto"));
            var btnPagar = driver.FindElement(By.CssSelector("button[type='submit']"));

            cuentaSelect.SelectByIndex(0);
            servicioField.SendKeys("Agua");
            referenciaField.SendKeys(referencia);
            montoField.SendKeys("5000");
            btnPagar.Click();

            wait.Until(d => d.Url.Contains("/Pagos/Receipt"));

            // Assert
            var comprobante = wait.Until(d => d.FindElement(By.CssSelector(".card-body")));
            resultadoObtenido = comprobante.Text.Contains("ID de operación") &&
                               comprobante.Text.Contains("Fecha");

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsTrue(comprobante.Text.Contains("ID de operación"), "Debe mostrar ID de operación");
            Assert.IsTrue(comprobante.Text.Contains("Fecha"), "Debe mostrar fecha");

            TakeScreenshot("test06_comprobante_pago");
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