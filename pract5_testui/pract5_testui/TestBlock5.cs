using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract5_testui
{
    public class TestBlock5 : IDisposable
    {

        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Search_notes()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]")).Click();
            Thread.Sleep(2000);

            var inputSearchNote = _webDriver.FindElement(By.Id("searchInput"));
            inputSearchNote.Click();
            Thread.Sleep(3000);

            inputSearchNote.SendKeys("An");
            Thread.Sleep(5000);

            _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li")).Click();
            Thread.Sleep(5000);

            var autorMess = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li/strong"));
            Assert.Contains("Anna", autorMess.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Search()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[3]")).Click();
            Thread.Sleep(5000);

            var inputSearchNote = _webDriver.FindElement(By.Id("searchInput"));
            inputSearchNote.Click();
            Thread.Sleep(5000);

            inputSearchNote.SendKeys("za");
            Thread.Sleep(5000);

            _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li")).Click();
            Thread.Sleep(2000);

            var autorMess = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li/strong"));
            Assert.Contains("zabzab", autorMess.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Cannot_delete_another_users_note()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            var searchInput = _webDriver.FindElement(By.Id("searchInput"));
            searchInput.Click();
            Thread.Sleep(3000);

            searchInput.SendKeys("zabzab");
            Thread.Sleep(3000);

            var liList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li"));
            liList.Click();
            Thread.Sleep(3000);

            var btnDelete = _webDriver.FindElement(By.Id("deleteBtn"));
            Assert.False(btnDelete.Enabled);

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
