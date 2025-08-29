using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;


public class HomePage
{
    private IWebDriver driver;
    public HomePage(IWebDriver driver)
    {
        this.driver = driver;
        PageFactory.InitElements(driver, this);
    }
    [FindsBy(How = How.XPath, Using = "//a[text()='Open New Account']")]
    private IWebElement openNewAccountBtn;

    [FindsBy(How = How.XPath, Using = "//select[@id='type']")]
    private IWebElement accountTypeDropdown;

    [FindsBy(How = How.XPath, Using = "//select[@id='fromAccountId']")]
    private IWebElement amountDropDown;

    [FindsBy(How = How.XPath, Using = "//select[@id='fromAccountId']//option[1]")]
    IWebElement selectAmount;
    public IWebElement getAcccountTypeDropdown()
    {
        return accountTypeDropdown;
    }

    public IWebElement getAmoutTypeDropDown()
    {
        return amountDropDown;
    }
    public void SelectAccountTypeByname(HomePage homePage, String item)

    {
        SelectElement select = new SelectElement(homePage.getAcccountTypeDropdown());
        select.SelectByText(item);
    }
    public void SelectAccountTypeByIndex(HomePage homePage, String indexValue)

    {

        SelectElement select = new SelectElement(homePage.getAcccountTypeDropdown());
        select.SelectByText(indexValue);
    }

    public void SelectAccountTypeByValue(HomePage homePage, String byValue)

    {

        SelectElement select = new SelectElement(homePage.getAcccountTypeDropdown());
        select.SelectByText(byValue);
    }
    public void SelectAmountByValue()
    {
        //select.SelectByText(amountByValue);
        getAmoutTypeDropDown().Click();
        selectAmount.Click();

    }

    public void clickOnOpenNewAccountLink()
    {
        openNewAccountBtn.Click();
    }

    public IWebElement getOpenNewAccountBtn()
    {
        return openNewAccountBtn;
    }
}
 