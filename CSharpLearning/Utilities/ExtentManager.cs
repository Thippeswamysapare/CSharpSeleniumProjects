using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

public class ExtentManager
{
    
private static ExtentReports extent;
    private static ExtentSparkReporter spark;

    public static ExtentReports GetInstance()
    {
        if (extent == null)
        {
            String workindDir = Environment.CurrentDirectory; // Report step-1
            String projectDir = Directory.GetParent(workindDir).Parent.Parent.FullName;
            String reportPath = projectDir + "//index.html";
            spark = new ExtentSparkReporter(reportPath);
            extent = new ExtentReports();
            extent.AttachReporter(spark);
            // extent.AddSystemInfo("Hostname", "Local host");
            // extent.AddSystemInfo("Enviromant", "QA");
        }
        return extent;
    }
}

