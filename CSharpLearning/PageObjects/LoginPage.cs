using OpenQA.Selenium; 
using SeleniumExtras.PageObjects;

namespace CShaprLearning;

public class LoginPage
{
    private IWebDriver driver;
    public LoginPage(IWebDriver driver)
    {
        this.driver = driver;
        PageFactory.InitElements(driver, this); // this --> Current class object
    }


    [FindsBy(How = How.XPath, Using = "//input[@name='username']")]
    private IWebElement username;
    [FindsBy(How = How.XPath, Using = "//input[@name='password']")]
    private IWebElement password;

    [FindsBy(How = How.XPath, Using = "//input[@type='submit']")]
    private IWebElement loginBtn;

    [FindsBy(How = How.XPath, Using = "//h2[text()='Customer Login']")]
    private IWebElement customerLoginPage;
    [FindsBy(How = How.XPath, Using = "//p[contains(text(),'The username and password could not be verified')]")]
    private IWebElement loginErrorMsg;

    [FindsBy(How = How.XPath, Using = "//a[text()='Register']")]
    private IWebElement registerLink;
    [FindsBy(How = How.XPath, Using = "//div[@id='rightPanel']/h1")]
    private IWebElement errorMessage1;

    [FindsBy(How = How.XPath, Using = "//div[@id='rightPanel']/p")]
    IWebElement errorMessage2;

    public IWebElement getUserName()
    {
        return username;
    }

    public IWebElement getPassword()  // concept of Encapsulation - Hiding some details without exposing them
    {
        return password;
    }

    public IWebDriver getDriver()
    {
        return driver;
    }

    public IWebElement getLoginErrorMsg()
    {
        return loginErrorMsg;
    }

    public HomePage ValidLogin(String un, String pwd)
    {
        username.SendKeys(un);
        password.SendKeys(pwd);
        loginBtn.Click();
        return new HomePage(driver);

    }

    public RegisterPage clickOnRegisterLink()
    {
        registerLink.Click();
        return new RegisterPage(driver);
    }

    public void loginWithInvalidCredentials(String un, String pwd)
    {
        username.SendKeys(un);
        password.SendKeys(pwd);
        loginBtn.Click();
    }

    public String getErrorText()
    {
        return errorMessage1.Text;
    }
    public String getErrorMessage()
    {
        return errorMessage2.Text;
    }
}