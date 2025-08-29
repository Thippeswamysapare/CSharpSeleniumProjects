using System;
using System.Configuration;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using CShaprLearning.Utilities;
using ICSharpCode.SharpZipLib.Zip;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
namespace CShaprLearning;

public class BaseUtilites
{

    //public IWebDriver driver;

    String browserName;
    public ExtentReports extent; // Main Parent class -- responsible to lister all your test case result
                          // and update the result to the html report, generate html report
    public ExtentTest test; // generate the logs
    public static ExtentSparkReporter spark;
    public ThreadLocal<IWebDriver> driver = new ThreadLocal<IWebDriver>();
    //public ThreadLocal<ExtentTest> test = new ThreadLocal<ExtentTest>();

    [OneTimeSetUp]
    public void SetUpExtentReport()
    {
        extent = ExtentManager.GetInstance();
        
    }

    [SetUp]
    public void StartBrowser()
    {
        // Create entry for report for every test case
        
        browserName = TestContext.Parameters["browserName"];
        if (browserName == null)
        {
            browserName = ConfigurationManager.AppSettings["browser"];
        }
        //Console.WriteLine("browser name:- " + browserName);
        test = extent.CreateTest(TestContext.CurrentContext.Test.FullName);// class given by NUnit, Report step-2
        InitBrowser(browserName);
        driver.Value.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        driver.Value.Manage().Window.Maximize();
        driver.Value.Url = "https://parabank.parasoft.com/parabank/overview.htm";

    }

    public IWebDriver getDriver()
    {
        // Report step-3

        return driver.Value;
    }

    public void InitBrowser(String browserName)
    {
        Console.WriteLine("Browser name in side the method:- " + browserName);

        switch (browserName.ToLower())
        {
            case "chrome":
               // new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
                driver.Value = new ChromeDriver();
                break;

            case "firefox":
                //new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
                driver.Value = new FirefoxDriver();
                break;
  
            case "edge":
                //new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
                driver.Value = new EdgeDriver();
                break;

            default:
                throw new ArgumentException($"Unsupported browser: {browserName}");
        }

    }
    public static JsonReaderFile getDataParser()
    {
        return new JsonReaderFile();
    }

    [TearDown]
    public void AfterTest()
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        var stackTrace = TestContext.CurrentContext.Result.StackTrace;
        var errorMessage = TestContext.CurrentContext.Result.Message;
        DateTime time = DateTime.Now;
        String fileName = "Screenshot" + time.ToString("hh_mm_ss") + ".png";
        if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            // add screen shot
            test.Fail("Test Failed "+ errorMessage, captureScreenShot(driver.Value, fileName).Build());
            test.Log(Status.Fail, "Test case failed with logs " + stackTrace);
            
            
        }
        else if (status == NUnit.Framework.Interfaces.TestStatus.Passed)
        {
            test.Log(Status.Pass,"Test Pass");
        }

        driver.Value.Quit();
         
    }

    [OneTimeTearDown]
    public void TearDownReport()
    {
    extent.Flush(); // flush reports
    }

    public MediaEntityBuilder captureScreenShot(IWebDriver driver, String screenShotName)
    {
        ITakesScreenshot ts = (ITakesScreenshot)driver;
        String base64screenshot = ts.GetScreenshot().AsBase64EncodedString;
        //covert from base64 encoded to media entiry
        return MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64screenshot, screenShotName);
    }
}

