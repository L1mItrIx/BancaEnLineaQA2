using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class TransferenciaLimiteTest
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
        [TestCategory("Transferencia rechazada por límite diario")]
        public void Transferencia_ExcedeLimiteDiario_MuestraError()
        {
            // Arrange
            resultadoEsperado = true;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Transferencias/Create");

            var cuentaOrigenSelect = new SelectElement(wait.Until(d => d.FindElement(By.Name("cuentaOrigenId"))));
            var cuentaDestinoSelect = new SelectElement(driver.FindElement(By.Name("cuentaDestinoId")));
            var montoField = driver.FindElement(By.Name("monto"));
            var btnTransferir = driver.FindElement(By.CssSelector("button[type='submit']"));

            cuentaOrigenSelect.SelectByIndex(0);
            cuentaDestinoSelect.SelectByIndex(1);
            montoField.SendKeys("250000"); // Excede límite de ₡200,000
            btnTransferir.Click();

            // Assert
            var errorMessage = wait.Until(d => d.FindElement(By.CssSelector(".alert-danger")));
            resultadoObtenido = errorMessage.Text.Contains("Límite diario excedido");

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);

            TakeScreenshot("test05_limite_excedido");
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