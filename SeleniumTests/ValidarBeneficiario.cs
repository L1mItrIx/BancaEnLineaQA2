using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class ValidarBeneficiarioTest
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
        [TestCategory("Validación de beneficiario con cuenta inválida")]
        public void CrearBeneficiario_CuentaInvalida_MuestraError()
        {
            // Arrange
            resultadoEsperado = true;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Beneficiarios/Create");

            var aliasField = wait.Until(d => d.FindElement(By.Name("alias")));
            var bancoField = driver.FindElement(By.Name("banco"));
            var cuentaField = driver.FindElement(By.Name("numeroCuenta"));
            var btnGuardar = driver.FindElement(By.CssSelector("button[type='submit']"));

            aliasField.SendKeys("Test Error");
            bancoField.SendKeys("Banco Test");
            cuentaField.SendKeys("123"); // Cuenta inválida (muy corta)
            btnGuardar.Click();

            // Assert
            var errorMessage = wait.Until(d => d.FindElement(By.CssSelector(".alert-danger")));
            resultadoObtenido = errorMessage.Text.Contains("Cuenta inválida");

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);

            TakeScreenshot("test03_validacion_error");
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