using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumWithNUnit.Pages
{
    public class ToolShopLoginPage
    {
        private readonly IWebDriver driver;

        // Constructor
        public ToolShopLoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators
        private By usernameField = By.Id("username");
        private By emailField = By.CssSelector("[data-test='email']");
        private By passwordField = By.CssSelector("[data-test='password']");
        private By loginButton = By.CssSelector("[data-test='login-submit']");
        private By errorMessage = By.CssSelector("[data-test='login-error']");
        private By signInButton = By.CssSelector ("[data-test='nav-sign-in']");
        private By searchBox = By.Id("search-query");
        private By accountPageProfileButton = By.CssSelector("[data-test='nav-profile']");
        private By pageTitle = By.CssSelector("[data-test='page-title']");

        // Actions / Methods
        public void EnterUsername(string username)
        {
            driver.FindElement(usernameField).Clear();
            driver.FindElement(usernameField).SendKeys(username);
        }

        public void EnterEmail(string email)
        {
            driver.FindElement(emailField).Clear();
            driver.FindElement(emailField).SendKeys(email);
        }

        public void EnterPassword(string password)
        {
            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);
        }

        public void ClickLogin()
        {
            driver.FindElement(loginButton).Click();
        }

        public void Login(string email, string password)
        {
            EnterEmail(email);
            EnterPassword(password);
            ClickLogin();
        }

        public string GetErrorMessage()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(errorMessage).Displayed);
            return driver.FindElement(errorMessage).Text;
        }

        public bool IsLoginButtonDisplayed()
        {
            return driver.FindElement(loginButton).Displayed;
        }

        public void ClickSignIn()
        {
            driver.FindElement(signInButton).Click();
        }

        public void WaitForAccount()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(accountPageProfileButton).Displayed);
        }

        public string GetPageTitle()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(pageTitle).Displayed);
            return driver.FindElement(pageTitle).Text;
        }
    }
}
