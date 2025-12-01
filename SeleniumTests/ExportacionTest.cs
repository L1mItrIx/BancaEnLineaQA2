using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class ExportacionTest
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
        [TestCategory("Exportación simulada de historial")]
        public void Historial_ExportarCSV_IniciaDescarga()
        {
            // Arrange
            resultadoEsperado = true;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Historial");

            var btnExportar = wait.Until(d => d.FindElement(By.LinkText("Exportar CSV")));
            btnExportar.Click();

            // Esperar para que la descarga se inicie
            Thread.Sleep(2000);

            // Assert
            // Verificar que no hay errores visibles en la página
            var alerts = driver.FindElements(By.CssSelector(".alert-danger"));
            resultadoObtenido = alerts.Count == 0;

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsTrue(alerts.Count == 0, "No debe haber mensajes de error después de exportar");

            TakeScreenshot("test08_exportacion");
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