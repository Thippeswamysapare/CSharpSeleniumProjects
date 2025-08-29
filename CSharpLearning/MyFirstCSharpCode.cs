using System;
using System.Diagnostics;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace CShaprLearning;

public class MyFirstCSharpCode
{
    public required IWebDriver driver;
     
    public void Test1()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
        driver.FindElement(By.XPath("//input[@name='username']")).SendKeys("thippeswamy");
        driver.FindElement(By.XPath("//input[@name='password']")).SendKeys("Bh00mi@123");
        driver.FindElement(By.XPath("//input[@type='submit']")).Click();
        Thread.Sleep(3000);
        driver.FindElement(By.XPath("//a[text()='Log Out']")).Click();
        Console.WriteLine("Landing page name: " + driver.Title);
        

    }
    //[TearDown]
    public void closeBrowser()
    {
        Console.WriteLine("Closing the window..........");
        driver.Quit();
    }
}