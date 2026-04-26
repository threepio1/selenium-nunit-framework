using NUnit.Framework.Legacy;
using OpenQA.Selenium;

namespace SeleniumWithNUnit.Tests.UI
{
    public class SimpleExampleTests : BaseTest
    {
        [Test]
        public void VerifyGoogleTitle()
        {
            driver.Navigate().GoToUrl("https://www.google.com/");

            //Current based way to assert
            Assert.That(driver.Title, Is.EqualTo("Google"));

            //Use the old way with 'using NUnit.Framework'
            ClassicAssert.AreEqual("Google", driver.Title);

            //Old way
            //Assert.AreEqual("Google", driver.Title);
        }

        [Test]
        public void VerifySearchBar()
        {
            driver.Navigate().GoToUrl("https://www.google.com/");
            IWebElement searchBar = driver.FindElement(By.Name("q"));
            ClassicAssert.IsNotNull(searchBar);
        }

        [Test]
        public void VerifyGoogleLogo()
        {
            driver.Navigate().GoToUrl("https://www.google.com/");
            IWebElement googleLogo = driver.FindElement(By.Id("hplogo"));
            ClassicAssert.IsNotNull(googleLogo);
        }
    }
}
