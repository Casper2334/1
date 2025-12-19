using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace VetAppointmentMvc.Tests
{
    public class ClientsSeleniumTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "https://localhost:7206"; 
        private readonly WebDriverWait _wait;

        public ClientsSeleniumTests()
        {
            var options = new ChromeOptions();
            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        [Fact]
        public void Client01_CreateValidClient_Success()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");

            _wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);

            _driver.FindElement(By.Id("FullName")).SendKeys("Олег Сидоренко");
            _driver.FindElement(By.Id("Phone")).SendKeys("+380501234567");

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати')]")).Click();

            _wait.Until(d => d.Url.Contains("/Clients"));
            Assert.Contains("Олег Сидоренко", _driver.PageSource);
        }

        [Fact]
        public void Client02_EmptyFullName_ShowsError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");

            _wait.Until(d => d.FindElement(By.Id("Phone")).Displayed);

            _driver.FindElement(By.Id("Phone")).SendKeys("+380501234567");

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати')]")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));

            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Client03_EmptyPhone_ShowsError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");

            _wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);

            _driver.FindElement(By.Id("FullName")).SendKeys("Тест Ім'я");

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати')]")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));

            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Client04_IndexPage_Loads()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients");

            _wait.Until(d => d.FindElement(By.TagName("h1")).Displayed);
            Assert.Contains("Власники", _driver.PageSource);
        }

        [Fact]
        public void Client05_CreateButton_Navigates()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients");

            _wait.Until(d => d.FindElement(By.LinkText("Додати власника")).Displayed);

            var button = _driver.FindElement(By.LinkText("Додати власника"));
            button.Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));
            Assert.Contains("Додати власника", _driver.PageSource);
        }

        [Fact]
        public void Client06_FormFields_Visible()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");

            _wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);

            Assert.True(_driver.FindElement(By.Id("FullName")).Displayed);
            Assert.True(_driver.FindElement(By.Id("Phone")).Displayed);
        }

        [Fact]
        public void Client07_DeleteClientWithoutPets_Success()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");

            _wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);

            _driver.FindElement(By.Id("FullName")).SendKeys("Видалити мене тест");
            _driver.FindElement(By.Id("Phone")).SendKeys("+380991112233");

            _driver.FindElement(By.XPath("//button[contains(text(),'Додати')]")).Click();

            _wait.Until(d => d.Url.Contains("/Clients"));

            var deleteLink = _wait.Until(d => d.FindElement(By.XPath("//td[contains(text(),'Видалити мене тест')]/following-sibling::td/a[contains(text(),'Видалити')]")));
            deleteLink.Click();

            var confirmButton = _wait.Until(d => d.FindElement(By.CssSelector("button.btn-danger")));
            confirmButton.Click();

            _wait.Until(d => d.Url.Contains("/Clients"));
            Assert.DoesNotContain("Видалити мене тест", _driver.PageSource);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}