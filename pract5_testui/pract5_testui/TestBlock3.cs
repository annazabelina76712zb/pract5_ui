using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract5_testui
{
    public class TestBlock3 : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Save_empty()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(5000);

            var inputNoteTitle = _webDriver.FindElement(By.Id("noteTitle"));
            inputNoteTitle.Click();

            string message = inputNoteTitle.GetAttribute("validationMessage");
            Assert.Contains("Заполните это поле.", message);

            _webDriver.Close();
        }

        [Fact]
        public void Note_username()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[12]")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.Id("shareUsername")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(5000);

            var messageExit = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("Укажите логин пользователя для совместного доступа.", messageExit.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Note_validusername()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            _webDriver.FindElement(By.Id("newNoteBtn")).Click();
            Thread.Sleep(2000);

            var inputNoteTitle = _webDriver.FindElement(By.Id("noteTitle"));
            inputNoteTitle.Click();
            Thread.Sleep(2000);

            inputNoteTitle.SendKeys("Заметка");
            Thread.Sleep(2000);

            _webDriver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(5000);

            var inputShareUsername = _webDriver.FindElement(By.Id("shareUsername"));
            inputShareUsername.Click();
            Thread.Sleep(5000);

            inputShareUsername.SendKeys("anya");
            Thread.Sleep(5000);

            _webDriver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(5000);

            var messageExit = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]/span"));
            Assert.Contains("Доступ успешно выдан.", messageExit.Text);

            _webDriver.Close();
        }

        [Fact]
        public void Notes_listdisplays()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            var notesList = _webDriver.FindElement(By.Id("notesList"));
            Assert.True(notesList.Displayed);
            Assert.True(notesList.FindElements(By.TagName("li")).Count > 0);

            _webDriver.Close();
        }

        [Fact]
        public void Note_title()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            _webDriver.FindElement(By.Id("authUsername")).SendKeys("annaZA");
            _webDriver.FindElement(By.Id("authPassword")).SendKeys("qwe123");
            _webDriver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(5000);

            var noteTitle = _webDriver.FindElement(By.Id("noteTitle"));
            noteTitle.SendKeys("Новая заметка");
            Assert.Equal("Новая заметка", noteTitle.GetAttribute("value"));

            _webDriver.Close();
        }

        public void Dispose()
        {
            _webDriver?.Dispose();
        }
    }
}
