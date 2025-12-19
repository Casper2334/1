using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace VetAppointmentMvc.Tests
{
    public class PetsSeleniumTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "https://localhost:7206";
        private readonly WebDriverWait _wait;

        public PetsSeleniumTests()
        {
            var options = new ChromeOptions();
            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        [Fact]
        public void Pet01_CreateValidPet_Success()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets/Create");

            _wait.Until(d => d.FindElement(By.Id("Name")).Displayed);

            _driver.FindElement(By.Id("Name")).SendKeys("Мурка");
            _driver.FindElement(By.Id("Species")).SendKeys("Кіт");
            _driver.FindElement(By.Id("Age")).SendKeys("2");

            var clientSelect = new SelectElement(_driver.FindElement(By.Id("ClientId")));
            clientSelect.SelectByIndex(1);

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати тварину')]")).Click();

            _wait.Until(d => d.Url.Contains("/Pets"));
            Assert.Contains("Мурка", _driver.PageSource);
        }

        [Fact]
        public void Pet02_EmptyName_ShowsError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets/Create");

            _wait.Until(d => d.FindElement(By.Id("Name")).Displayed);

            _driver.FindElement(By.Id("Species")).SendKeys("Собака");
            _driver.FindElement(By.Id("Age")).SendKeys("4");

            var clientSelect = new SelectElement(_driver.FindElement(By.Id("ClientId")));
            clientSelect.SelectByIndex(1);

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати тварину')]")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));

            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Pet03_NoClientSelected_ShowsError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets/Create");

            _wait.Until(d => d.FindElement(By.Id("Name")).Displayed);

            _driver.FindElement(By.Id("Name")).SendKeys("Тест без власника");
            _driver.FindElement(By.Id("Species")).SendKeys("Кіт");
            _driver.FindElement(By.Id("Age")).SendKeys("2");

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати тварину')]")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));

            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Pet04_IndexPage_Loads()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets");

            _wait.Until(d => d.FindElement(By.TagName("h1")).Displayed);
            Assert.Contains("Тварини", _driver.PageSource);
        }

        [Fact]
        public void Pet05_CreateButton_Navigates()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets");

            var button = _driver.FindElement(By.LinkText("Додати тварину"));
            button.Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));
            Assert.Contains("Додати нову тварину", _driver.PageSource);
        }

        [Fact]
        public void Pet06_FormFields_Visible()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets/Create");

            _wait.Until(d => d.FindElement(By.Id("Name")).Displayed);

            Assert.True(_driver.FindElement(By.Id("Name")).Displayed);
            Assert.True(_driver.FindElement(By.Id("Species")).Displayed);
            Assert.True(_driver.FindElement(By.Id("Age")).Displayed);
            Assert.True(_driver.FindElement(By.Id("ClientId")).Displayed);
        }

        [Fact]
        public void Pet07_DeletePet_Success()
        {
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets");

         
            _wait.Until(d => d.PageSource.Contains("Барсік") || d.PageSource.Contains("Рекс"));

          
            var deleteLink = _wait.Until(d => d.FindElement(By.XPath("(//a[contains(text(),'Видалити')])[1]")));
            deleteLink.Click();

        
            var confirmButton = _wait.Until(d => d.FindElement(By.CssSelector("button.btn-danger")));
            confirmButton.Click();

          
            _wait.Until(d => d.Url.Contains("/Pets"));

            Assert.False(_driver.PageSource.Contains("Барсік") && _driver.PageSource.Contains("Рекс") && _driver.PageSource.Contains("видалена тварина"), "Тварина мала бути видалена");
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}