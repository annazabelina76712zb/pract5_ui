using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace pract5_testui
{
    public class TestBlock2 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Login()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(3000);

            var btnNewNote = _webDriver.FindElement(By.Id("newNoteBtn"));
            Assert.Equal("Новая заметка", btnNewNote.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Login_invalid_password()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("asassa");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(3000);

            var messageBadLogin = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("Неверный логин или пароль.", messageBadLogin.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Register_newuser()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            var regBtn = _webDriver.FindElement(By.Id("registerTab"));
            regBtn.Click();
            Thread.Sleep(2000);

            var userInput = _webDriver.FindElement(By.Id("authUsername"));
            userInput.SendKeys("anya");

            var passwordInput = _webDriver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("anya12");

            var btnEnterLink = _webDriver.FindElement(By.Id("authSubmit"));
            btnEnterLink.Click();
            Thread.Sleep(3000);

            var messageGoodReg = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("Регистрация успешна. Теперь выполните вход.", messageGoodReg.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Logout_message()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("logoutBtn")).Click();
            Thread.Sleep(5000);

            var messageExit = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("Вы вышли из системы.", messageExit.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Register_error()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("registerTab")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            var errorMessage = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("уже существует", errorMessage.Text);

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
