using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class AccesibilidadTest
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
        }

        [TestMethod]
        [TestCategory("Accesibilidad básica - tab order y labels")]
        public void Login_NavegacionConTeclado_OrdenLogico()
        {
            // Arrange
            resultadoEsperado = true;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Account/Login");

            var usernameField = wait.Until(d => d.FindElement(By.Name("username")));
            usernameField.Click();

            // Simular navegación con Tab
            usernameField.SendKeys(Keys.Tab);

            var activeElement = driver.SwitchTo().ActiveElement();
            var passwordField = driver.FindElement(By.Name("password"));

            // Assert - Verificar que el foco pasó al campo de contraseña
            string activeElementName = activeElement.GetAttribute("name");
            resultadoObtenido = (activeElementName == "password");

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.AreEqual("password", activeElementName, "El foco debe pasar al campo de contraseña");

            // Verificar que existen labels
            var labels = driver.FindElements(By.TagName("label"));
            Assert.IsTrue(labels.Count >= 2, "Debe haber al menos 2 labels en el formulario");

            // Verificar labels específicos
            var usernameLabel = driver.FindElements(By.XPath("//label[contains(text(), 'Usuario')]"));
            var passwordLabel = driver.FindElements(By.XPath("//label[contains(text(), 'Contraseña')]"));

            Assert.IsTrue(usernameLabel.Count > 0, "Debe existir label para Usuario");
            Assert.IsTrue(passwordLabel.Count > 0, "Debe existir label para Contraseña");

            TakeScreenshot("test10_accesibilidad");
        }

        [TestMethod]
        [TestCategory("Accesibilidad - estructura de formularios")]
        public void Formularios_TienenLabelsAsociados_Correcto()
        {
            // Arrange
            resultadoEsperado = true;
            RealizarLogin();

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Beneficiarios/Create");

            var labels = wait.Until(d => d.FindElements(By.TagName("label")));
            var inputs = driver.FindElements(By.CssSelector("input[name], select[name]"));

            // Assert
            resultadoObtenido = labels.Count >= 3 && inputs.Count >= 3;

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsTrue(labels.Count >= 3, "Debe haber al menos 3 labels en el formulario de beneficiarios");
            Assert.IsTrue(inputs.Count >= 3, "Debe haber al menos 3 campos de entrada");

            TakeScreenshot("test10_formulario_accesible");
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