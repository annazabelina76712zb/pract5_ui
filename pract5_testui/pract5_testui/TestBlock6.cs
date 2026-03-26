using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract5_testui
{
    public class TestBlock6 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Before_delete()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("nana");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("123456");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(3000);

            _webDriver.FindElement(By.Id("noteTitle")).SendKeys("Заметка для удаления");
            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.Id("deleteBtn")).Click();
            Thread.Sleep(1000);

            IAlert alert = _webDriver.SwitchTo().Alert();
            Assert.Contains("удалить", alert.Text.ToLower());

            alert.Dismiss();
            Thread.Sleep(1000);

            var notesList = _webDriver.FindElement(By.Id("notesList"));
            Assert.True(notesList.FindElements(By.TagName("li")).Count > 0);

            _webDriver.Close();
        }

        [Fact]
        public void Check_btn_delete()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            IWebElement btnDeleteCheck = _webDriver.FindElement(By.Id("deleteBtn"));
            btnDeleteCheck.Click();
            Assert.False(btnDeleteCheck.Enabled);

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
