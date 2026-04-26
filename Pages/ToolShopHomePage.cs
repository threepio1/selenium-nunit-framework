using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumWithNUnit.Pages
{
    public class ToolShopHomePage
    {
        private readonly IWebDriver driver;


        // Constructor
        public ToolShopHomePage(IWebDriver driver)
        {
            this.driver = driver;

        }


        // Locators

        private By searchBox = By.Id("search-query");
        private By submitButton = By.CssSelector("[data-test='search-submit']");
        private By submitButtonAlt = By.CssSelector("button[type='submit'][data-test='search-submit']");

        // Actions / Methods
        public void EnterSearch(string username)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(searchBox));
            driver.FindElement(searchBox).Clear();
            driver.FindElement(searchBox).SendKeys(username);
            Thread.Sleep(1000);
            driver.FindElement(submitButton).Click();
            Thread.Sleep(5000);

        }


        //public void EnterPassword(string password)
        //{
        //    driver.FindElement(passwordField).Clear();
        //    driver.FindElement(passwordField).SendKeys(password);
        //}

        //public void ClickLogin()
        //{
        //    driver.FindElement(loginButton).Click();
        //}

        //public void Login(string username, string password)
        //{
        //    EnterUsername(username);
        //    EnterPassword(password);
        //    ClickLogin();
        //}

        //public string GetErrorMessage()
        //{
        //    return driver.FindElement(errorMessage).Text;
        //}

        //public bool IsLoginButtonDisplayed()
        //{
        //    return driver.FindElement(loginButton).Displayed;
        //}
    }
}
