using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class GestionBeneficiarioTest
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
        [TestCategory("Edición y eliminación de beneficiario")]
        public void Beneficiario_EditarYEliminar_FuncionaCorrectamente()
        {
            // Arrange
            resultadoEsperado = true;
            string aliasOriginal = $"Para Editar {DateTime.Now.Ticks}";
            string nuevoAlias = $"Editado {DateTime.Now.Ticks}";

            // Crear beneficiario
            driver.Navigate().GoToUrl($"{BaseUrl}/Beneficiarios/Create");

            var aliasField = wait.Until(d => d.FindElement(By.Name("alias")));
            var bancoField = driver.FindElement(By.Name("banco"));
            var cuentaField = driver.FindElement(By.Name("numeroCuenta"));
            var btnGuardar = driver.FindElement(By.CssSelector("button[type='submit']"));

            aliasField.SendKeys(aliasOriginal);
            bancoField.SendKeys("Banco Test");
            cuentaField.SendKeys("98765432109876");
            btnGuardar.Click();

            wait.Until(d => d.Url.Contains("/Beneficiarios") && !d.Url.Contains("/Create"));

            // Act - Editar
            var table = driver.FindElement(By.CssSelector("table tbody"));
            var firstRow = table.FindElements(By.TagName("tr"))[0];
            var btnEditar = firstRow.FindElement(By.LinkText("Editar"));
            btnEditar.Click();

            wait.Until(d => d.Url.Contains("/Beneficiarios/Edit"));

            var aliasEditField = wait.Until(d => d.FindElement(By.Name("alias")));
            aliasEditField.Clear();
            aliasEditField.SendKeys(nuevoAlias);

            var btnGuardarEdit = driver.FindElement(By.CssSelector("button[type='submit']"));
            btnGuardarEdit.Click();

            wait.Until(d => d.Url.Contains("/Beneficiarios") && !d.Url.Contains("/Edit"));

            // Assert - Verificar edición
            table = driver.FindElement(By.CssSelector("table tbody"));
            bool foundEdited = table.Text.Contains(nuevoAlias);

            Assert.IsTrue(foundEdited, "El alias editado debe aparecer en la tabla");

            TakeScreenshot("test09_beneficiario_editado");

            // Act - Eliminar
            firstRow = table.FindElements(By.TagName("tr"))[0];
            var btnEliminar = firstRow.FindElement(By.CssSelector("button.btn-outline-danger"));
            btnEliminar.Click();

            // Aceptar confirmación de JavaScript
            var alert = wait.Until(d => {
                try { return driver.SwitchTo().Alert(); }
                catch { return null; }
            });

            if (alert != null)
            {
                alert.Accept();
            }

            Thread.Sleep(1000);

            // Assert - Verificar eliminación
            table = driver.FindElement(By.CssSelector("table tbody"));
            bool foundAfterDelete = table.Text.Contains(nuevoAlias);
            resultadoObtenido = !foundAfterDelete;

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.IsFalse(foundAfterDelete, "El beneficiario no debe aparecer después de eliminarlo");

            TakeScreenshot("test09_beneficiario_eliminado");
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