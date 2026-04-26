using SeleniumWithNUnit.Pages;

namespace SeleniumWithNUnit.Tests.UI
{
    [TestFixture]
    public class ToolShopDemo : BaseTest
    {
        [Test]
        public void VerifyPageTitle()
        {
            driver.Navigate().GoToUrl("https://practicesoftwaretesting.com/");

            Assert.That(driver.Title, Is.EqualTo("Practice Software Testing - Toolshop - v5.0"));

        }

        [Test]
        public void VerifySearchBar()
        {
            driver.Navigate().GoToUrl("https://practicesoftwaretesting.com/");
            var homePage = new ToolShopHomePage(driver);
            homePage.EnterSearch("wrench");

            //ClassicAssert.IsNotNull(searchBar);
        }

        [Test]
        [TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.FromJson))] 
        public void VerifyUserLogin(string username, string role, string email, string password, string expected)
        {
            driver.Navigate().GoToUrl("https://practicesoftwaretesting.com/");
            var loginPage = new ToolShopLoginPage(driver);

            loginPage.ClickSignIn();
            loginPage.Login(email, password);

            if (expected == "success")
            {
                if (role == "admin")
                    Assert.That(loginPage.GetPageTitle, Is.EqualTo("Sales over the years"));
                else
                    Assert.That(loginPage.GetPageTitle, Is.EqualTo("My account"));
            }
            else
            {
                Assert.That(loginPage.GetErrorMessage(), Is.Not.Null);
            }

        }

    }
}

