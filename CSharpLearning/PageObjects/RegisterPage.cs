using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
namespace CShaprLearning;

public class RegisterPage
{
    IWebDriver driver;
    public RegisterPage(IWebDriver driver)
    {
        this.driver = driver;
        PageFactory.InitElements(driver, this);
    }

    [FindsBy(How = How.Id, Using = "customer.firstName")]
    IWebElement customerFirstname;

    [FindsBy(How = How.Id, Using = "customer.lastName")]
    IWebElement customerLastname;
    [FindsBy(How = How.Id, Using = "customer.address.street")]
    IWebElement customerAddress;

    [FindsBy(How = How.Id, Using = "customer.address.city")]
    IWebElement city;

    [FindsBy(How = How.Id, Using = "customer.address.state")]
    IWebElement state;

    [FindsBy(How = How.Id, Using = "customer.address.zipCode")]
    IWebElement zipCode;

    [FindsBy(How = How.Id, Using = "customer.phoneNumber")]
    IWebElement phoneNumber;

    [FindsBy(How = How.Id, Using = "customer.ssn")]
    IWebElement customerSSN;

    [FindsBy(How = How.Id, Using = "customer.username")]
    IWebElement customerName;

    [FindsBy(How = How.Id, Using = "customer.password")]
    IWebElement customerPassword;

    [FindsBy(How = How.Id, Using = "repeatedPassword")]
    IWebElement confirmPassword;

    [FindsBy(How = How.XPath, Using = "//input[@value='Register']")]
    IWebElement submitBtn;
    [FindsBy(How = How.XPath, Using = "//h1[@class='title']")]
    IWebElement welcomeMessage;

    [FindsBy(How = How.XPath, Using = "//div[@id='rightPanel']/p")]
    IWebElement userCreationSuccessfulMg;
    public void RegisterNewuser(String firstName, String lastName)
    {
        customerFirstname.SendKeys(firstName);
        Thread.Sleep(3000);
        customerLastname.SendKeys(lastName);
        customerAddress.SendKeys("36, KR Puram");
        state.SendKeys("Karnataka");
        city.SendKeys("Benagluru");
        zipCode.SendKeys("560001");
        phoneNumber.SendKeys("89818282822");
        customerSSN.SendKeys("12345");
        customerName.SendKeys(firstName);
        customerPassword.SendKeys("Pass@123");
        confirmPassword.SendKeys("Pass@1234");
        submitBtn.Click();

    }

    public IWebElement getWelComeMsg()
    {
        return welcomeMessage;
    }

    public IWebElement getUserCreationSuccessfulMessage()
    {
        return userCreationSuccessfulMg;
    }
}