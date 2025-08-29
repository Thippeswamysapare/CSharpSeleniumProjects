using System.Configuration;
using NUnit.Framework;
using Bogus;
namespace CShaprLearning;

public class LoginWithTestDataJSON : BaseUtilites
{
    [Test, Category("Login1")]
    // [TestCase("swamy1", "Pass@123")] // Attributes declated test data at global level
    // [TestCase("swamy2", "Pass@123")]
    [TestCaseSource("AddTestDataConfig")]
    [Parallelizable(ParallelScope.All)]
    public void loginToParaBank(String username, String Password)
    {
        LoginPage loginPage = new LoginPage(getDriver());
        HomePage homePage = loginPage.ValidLogin(username, Password);
    }

   
    public static IEnumerable<TestCaseData> AddTestDataConfig()
    {
        yield return new TestCaseData(getDataParser().extractData("username"),
        getDataParser().extractData("password"));
        yield return new TestCaseData("swamy1", getDataParser().extractData("password"));
        yield return new TestCaseData("swamy2", "Pass@123");
    }

}
// NUnit framework