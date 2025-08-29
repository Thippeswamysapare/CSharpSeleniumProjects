
using System.ComponentModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools;
using OpenQA.Selenium.DevTools.V136.FedCm;
using OpenQA.Selenium.Support.UI;
using CategoryAttribute = NUnit.Framework.CategoryAttribute;


namespace CShaprLearning;

public class OpenAccount : BaseUtilites
{
    [Test, Category("Smoke1")]
    public void Test1()
    {
       LoginPage loginPage = new LoginPage(getDriver());
         
            HomePage homePage = loginPage.ValidLogin(getDataParser().extractData("username"),
            getDataParser().extractData("password"));
            Thread.Sleep(3000);
             Console.WriteLine("Landing page name: " + getDriver().Title);
              
                homePage.clickOnOpenNewAccountLink();
                Thread.Sleep(3000);
                homePage.SelectAccountTypeByname(homePage, "SAVINGS");
                Thread.Sleep(2000);
                homePage.SelectAmountByValue();
                Thread.Sleep(4000);
                getDriver().FindElement(By.XPath("//a[text()='Accounts Overview']")).Click();
                Thread.Sleep(6000);
                String totalAmount = getDriver().FindElement(By.XPath("//table[@id='accountTable']//b[text()='Total']/following::td[1]/b")).Text.ToString();
                Console.WriteLine("Browser name in side the method:- " + totalAmount);
            }
            
         
         
    }
   
 