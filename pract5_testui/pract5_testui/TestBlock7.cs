using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract5_testui
{
    public class TestBlock7 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Note_creation()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("nana");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("123456");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(3000);

            _webDriver.FindElement(By.Id("noteTitle")).SendKeys("Заметка для проверки сообщения");
            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            var message = _webDriver.FindElement(By.Id("message"));
            Assert.True(message.Displayed);
            Assert.Contains("Заметка создана", message.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Validation_message()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("nana");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("123456");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(3000);

            _webDriver.FindElement(By.Id("noteTitle")).Clear();
            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(1000);

            var titleInput = _webDriver.FindElement(By.Id("noteTitle"));
            string validationMessage = titleInput.GetAttribute("validationMessage");
            Assert.Contains("заполните это поле", validationMessage.ToLower());

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
