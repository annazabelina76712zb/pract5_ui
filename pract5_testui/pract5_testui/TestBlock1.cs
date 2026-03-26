using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace pract5_testui
{
    public class TestBlock1 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();


        [Fact]
        public void Login_button()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            var btnEnterEnabled = _webDriver.FindElement(By.Id("authSubmit"));
            Assert.True(btnEnterEnabled.Enabled);

            _webDriver.Close();
        }

        [Fact]
        public void Registertab_and_clickbutton()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("registerTab")).Click();
            Thread.Sleep(5000);

            var submitBtn = _webDriver.FindElement(By.Id("authSubmit"));
            submitBtn.Click();
            Thread.Sleep(5000);

            Assert.True(submitBtn.Displayed);
            Assert.True(submitBtn.Enabled);

            _webDriver.Close();
        }

        [Fact]
        public void Empty_login()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            var userInput = _webDriver.FindElement(By.Id("authUsername"));

            var btnEnterLink = _webDriver.FindElement(By.Id("authSubmit"));
            btnEnterLink.Click();
            Thread.Sleep(5000);

            string message = userInput.GetAttribute("validationMessage");
            Assert.Contains("Заполните это поле.", message);

            _webDriver.Close();
        }

        [Fact]
        public void Login_than_3()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            var userLoginInput = _webDriver.FindElement(By.Id("authUsername"));
            userLoginInput.SendKeys("aa");

            var btnEnterLink = _webDriver.FindElement(By.Id("authSubmit"));
            btnEnterLink.Click();
            Thread.Sleep(5000);

            string message = userLoginInput.GetAttribute("validationMessage");
            Assert.Contains("Минимально допустимое количество символов: 3.", message);

            _webDriver.Close();
        }

        [Fact]
        public void Password_than_6()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            var userLoginInput = _webDriver.FindElement(By.Id("authUsername"));
            userLoginInput.SendKeys("aaa");

            var userPasswordInput = _webDriver.FindElement(By.Id("authPassword"));
            userPasswordInput.SendKeys("11");

            var btnEnterLink = _webDriver.FindElement(By.Id("authSubmit"));
            btnEnterLink.Click();
            Thread.Sleep(5000);

            string message = userPasswordInput.GetAttribute("validationMessage");
            Assert.Contains("Минимально допустимое количество символов: 6.", message);

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}