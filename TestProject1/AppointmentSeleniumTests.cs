using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace VetAppointmentMvc.Tests
{
    public class AppointmentSeleniumTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "https://localhost:7206"; 
        private readonly WebDriverWait _wait;

        public AppointmentSeleniumTests()
        {
            var options = new ChromeOptions();
            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        private void EnsureClientAndPetExist()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Clients");
            if (!_driver.PageSource.Contains("Іван Петренко"))
            {
                _driver.Navigate().GoToUrl($"{_baseUrl}/Clients/Create");
                _wait.Until(d => d.FindElement(By.Id("FullName")).Displayed);
                _driver.FindElement(By.Id("FullName")).SendKeys("Іван Петренко");
                _driver.FindElement(By.Id("Phone")).SendKeys("+380991234567");
                _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
                _wait.Until(d => d.Url.Contains("/Clients"));
            }

            _driver.Navigate().GoToUrl($"{_baseUrl}/Pets");
            if (!_driver.PageSource.Contains("Барсік"))
            {
                _driver.Navigate().GoToUrl($"{_baseUrl}/Pets/Create");
                _wait.Until(d => d.FindElement(By.Id("Name")).Displayed);
                _driver.FindElement(By.Id("Name")).SendKeys("Барсік");
                _driver.FindElement(By.Id("Species")).SendKeys("Кіт");
                _driver.FindElement(By.Id("Age")).SendKeys("3");

                var clientSelect = new SelectElement(_driver.FindElement(By.Id("ClientId")));
                clientSelect.SelectByIndex(1);

                _driver.FindElement(By.XPath("//button[contains(text(),'Додати тварину')]")).Click();
                _wait.Until(d => d.Url.Contains("/Pets"));
            }
        }

        private void EnterDate(string dateTimeString)
        {
            var dateField = _driver.FindElement(By.Name("DateTime"));
            dateField.Click();
            dateField.Clear();
            dateField.SendKeys(dateTimeString);
            dateField.SendKeys(Keys.Tab);
        }

        [Fact]
        public void Test01_CreateAppointment_ValidData_Success()
        {
            EnsureClientAndPetExist();

            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            var petSelect = new SelectElement(_driver.FindElement(By.Name("PetId")));
            petSelect.SelectByText("Барсік");

            EnterDate("2025-12-25T10:00");
            _driver.FindElement(By.Name("Reason")).SendKeys("Вакцинація");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.Url.Contains("/Appointments"));
            Assert.Contains("Вакцинація", _driver.PageSource);
        }

        [Fact]
        public void Test02_CreateAppointment_DifferentPet_Success()
        {
            EnsureClientAndPetExist();

            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            var petSelect = new SelectElement(_driver.FindElement(By.Name("PetId")));
            petSelect.SelectByText("Барсік");

            EnterDate("2025-12-26T14:00");
            _driver.FindElement(By.Name("Reason")).SendKeys("Огляд");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.Url.Contains("/Appointments"));
            Assert.Contains("Огляд", _driver.PageSource);
        }

        [Fact]
        public void Test03_IndexPage_LoadsAndShowsData()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments");
            _wait.Until(d => d.FindElement(By.TagName("h1")).Displayed);
            Assert.Contains("Записи", _driver.PageSource);
        }

        [Fact]
        public void Test04_CreateButton_ExistsAndNavigates()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments");
            var createButton = _driver.FindElement(By.LinkText("Новий запис"));
            createButton.Click();
            _wait.Until(d => d.Url.EndsWith("/Create"));
            Assert.Contains("Записатися на прийом", _driver.PageSource);
        }

        [Fact]
        public void Test05_FormFields_AreVisible()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            Assert.True(_driver.FindElement(By.Name("PetId")).Displayed);
            Assert.True(_driver.FindElement(By.Name("DateTime")).Displayed);
            Assert.True(_driver.FindElement(By.Name("Reason")).Displayed);
        }

        [Fact]
        public void Test06_PastDate_ShowsError()
        {
            EnsureClientAndPetExist();

            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            var petSelect = new SelectElement(_driver.FindElement(By.Name("PetId")));
            petSelect.SelectByText("Барсік");

            EnterDate("2024-01-01T10:00"); 
            _driver.FindElement(By.Name("Reason")).SendKeys("Перевірка");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));
            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Test07_EmptyReason_ShowsError()
        {
            EnsureClientAndPetExist();

            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            var petSelect = new SelectElement(_driver.FindElement(By.Name("PetId")));
            petSelect.SelectByText("Барсік");

            EnterDate("2025-12-27T12:00");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.Url.EndsWith("/Create"));
            var errors = _driver.FindElements(By.CssSelector(".text-danger"));
            Assert.True(errors.Count > 0);
        }

        [Fact]
        public void Test08_InvalidDateFormat_StaysOnPage()
        {
            EnsureClientAndPetExist();

            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments/Create");
            _wait.Until(d => d.FindElement(By.Name("PetId")).Displayed);

            var petSelect = new SelectElement(_driver.FindElement(By.Name("PetId")));
            petSelect.SelectByText("Барсік");

            var dateField = _driver.FindElement(By.Name("DateTime"));
            dateField.Click();
            dateField.Clear();
            dateField.SendKeys("неправильна дата");

            _driver.FindElement(By.Name("Reason")).SendKeys("Тест");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.Contains("/Create", _driver.Url);
        }

        [Fact]
        public void Test09_Title_IsCorrect()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Appointments");
            _wait.Until(d => d.FindElement(By.TagName("h1")).Displayed);
            Assert.Contains("Записи", _driver.Title);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}