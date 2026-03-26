using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract5_testui
{
    public class TestBlock4 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Create_new_note()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            IWebElement inputNewNotetitle = _webDriver.FindElement(By.Id("noteTitle"));
            inputNewNotetitle.SendKeys("Новая заметка");
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(5000);

            const string xPathMessage = "//*[@id=\"message\"]/span";
            var mess = _webDriver.FindElement(By.XPath(xPathMessage));
            Assert.Contains("Заметка создана.", mess.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Update_note()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(5000);

            IWebElement inputRepeatNotetitle = _webDriver.FindElement(By.Id("noteContent"));
            inputRepeatNotetitle.SendKeys("Изменения заметки");
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(5000);

            IWebElement mess = _webDriver.FindElement(By.Id("message"));
            Assert.Contains("Заметка обновлена.", mess.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Delete_note()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("deleteBtn")).Click();
            Thread.Sleep(1000);

            IAlert alert = _webDriver.SwitchTo().Alert();
            Thread.Sleep(1000);

            alert.Accept();
            Thread.Sleep(2000);

            var mess = _webDriver.FindElement(By.Id("message"));
            Assert.Contains("Заметка удалена.", mess.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Filter_message()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("nana");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("123456");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("noteScopeFilter")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[3]")).Click();
            Thread.Sleep(5000);

            var notesList = _webDriver.FindElement(By.Id("notesList"));
            notesList.Click();
            Thread.Sleep(5000);

            var EmptyListMoteMessage = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li"));
            EmptyListMoteMessage.Click();
            Assert.Contains("Нет заметок. Создайте первую заметку.", EmptyListMoteMessage.Text);
            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
