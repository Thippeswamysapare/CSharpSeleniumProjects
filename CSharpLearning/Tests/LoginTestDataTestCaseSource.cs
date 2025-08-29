using System.Configuration;
using NUnit.Framework;

namespace CShaprLearning;

public class LoginTestDataTestCaseSource : BaseUtilites
{
    [Test]
    // [TestCase("swamy1", "Pass@123")] // Attributes declated test data at global level
    // [TestCase("swamy2", "Pass@123")]
    [TestCaseSource("AddTestDataConfig")]
    public void loginToParaBank(String username, String Password)
    {
        LoginPage loginPage = new LoginPage(getDriver());
        HomePage homePage = loginPage.ValidLogin(username, Password);
    }

    public IEnumerable<TestCaseData> AddTestDataConfig()
    {
        yield return new TestCaseData("swamy1", "Pass@123");
        yield return new TestCaseData("swamy1", "Pass@123");
        yield return new TestCaseData("swamy2", "Pass@123");
    }

}
// NUnit framework