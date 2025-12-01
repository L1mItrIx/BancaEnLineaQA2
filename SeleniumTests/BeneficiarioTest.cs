using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class BeneficiarioTest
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

            // Login previo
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
        [TestCategory("Alta de beneficiario - flujo feliz")]
        public void CrearBeneficiario_DatosValidos_ApareceEnGrilla()
        {
            // Arrange
            resultadoEsperado = true;
            string aliasTest = $"Test Beneficiario {DateTime.Now.Ticks}";

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Beneficiarios");

            var btnAgregar = wait.Until(d => d.FindElement(By.LinkText("Agregar")));
            btnAgregar.Click();

            wait.Until(d => d.Url.Contains("/Beneficiarios/Create"));

            var aliasField = driver.FindElement(By.Name("alias"));
            var bancoField = driver.FindElement(By.Name("banco"));
            var cuentaField = driver.FindElement(By.Name("numeroCuenta"));
            var btnGuardar = driver.FindElement(By.CssSelector("button[type='submit']"));

            aliasField.SendKeys(aliasTest);
            bancoField.SendKeys("Banco Nacional");
            cuentaField.SendKeys("12345678901234");
            btnGuardar.Click();

            wait.Until(d => d.Url.Contains("/Beneficiarios") && !d.Url.Contains("/Create"));

            // Assert
            var successMessage = wait.Until(d => d.FindElement(By.CssSelector(".alert-success")));
            Assert.IsTrue(successMessage.Text.Contains("agregado correctamente"));

            var table = driver.FindElement(By.CssSelector("table tbody"));
            resultadoObtenido = table.Text.Contains(aliasTest);

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);

            TakeScreenshot("test02_beneficiario_creado");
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