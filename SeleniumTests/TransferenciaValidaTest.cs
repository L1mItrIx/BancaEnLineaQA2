using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.SeleniumTests
{
    [TestClass]
    public class TransferenciaValidaTest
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
        [TestCategory("Transferencia válida - actualización visual de saldos")]
        public void Transferencia_MontoValido_ActualizaSaldos()
        {
            // Arrange
            resultadoEsperado = true;
            driver.Navigate().GoToUrl($"{BaseUrl}/Dashboard");

            var cards = wait.Until(d => d.FindElements(By.CssSelector(".card-body")));
            var saldoOrigenTexto = cards[0].FindElement(By.CssSelector("p.fs-4")).Text;
            var saldoDestinoTexto = cards[1].FindElement(By.CssSelector("p.fs-4")).Text;

            decimal saldoOrigenInicial = ExtraerMonto(saldoOrigenTexto);
            decimal saldoDestinoInicial = ExtraerMonto(saldoDestinoTexto);
            decimal montoTransferir = 10000m;

            // Act
            driver.Navigate().GoToUrl($"{BaseUrl}/Transferencias/Create");

            var cuentaOrigenSelect = new SelectElement(wait.Until(d => d.FindElement(By.Name("cuentaOrigenId"))));
            var cuentaDestinoSelect = new SelectElement(driver.FindElement(By.Name("cuentaDestinoId")));
            var montoField = driver.FindElement(By.Name("monto"));
            var btnTransferir = driver.FindElement(By.CssSelector("button[type='submit']"));

            cuentaOrigenSelect.SelectByIndex(0);
            cuentaDestinoSelect.SelectByIndex(1);
            montoField.SendKeys(montoTransferir.ToString());
            btnTransferir.Click();

            wait.Until(d => d.Url.Contains("/Accounts/Overview"));

            driver.Navigate().GoToUrl($"{BaseUrl}/Dashboard");
            cards = wait.Until(d => d.FindElements(By.CssSelector(".card-body")));

            decimal saldoOrigenFinal = ExtraerMonto(cards[0].FindElement(By.CssSelector("p.fs-4")).Text);
            decimal saldoDestinoFinal = ExtraerMonto(cards[1].FindElement(By.CssSelector("p.fs-4")).Text);

            // Assert
            decimal saldoOrigenEsperado = saldoOrigenInicial - montoTransferir;
            decimal saldoDestinoEsperado = saldoDestinoInicial + montoTransferir;

            resultadoObtenido = (saldoOrigenFinal == saldoOrigenEsperado) &&
                               (saldoDestinoFinal == saldoDestinoEsperado);

            Assert.AreEqual(resultadoEsperado, resultadoObtenido);
            Assert.AreEqual(saldoOrigenEsperado, saldoOrigenFinal, "Saldo origen no se actualizó correctamente");
            Assert.AreEqual(saldoDestinoEsperado, saldoDestinoFinal, "Saldo destino no se actualizó correctamente");

            TakeScreenshot("test04_transferencia_exitosa");
        }

        private decimal ExtraerMonto(string texto)
        {
            var cleaned = texto.Replace("₡", "").Replace(",", "").Trim();
            return decimal.Parse(cleaned);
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