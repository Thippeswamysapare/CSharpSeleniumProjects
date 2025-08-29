using NUnit.Framework;

namespace CShaprLearning;

public class LoginToParaBank : BaseUtilites
{
    [Test, Category("Login")]
    [Parallelizable(ParallelScope.Self)]
    public void validLogin()
    {
        LoginPage loginPage = new LoginPage(getDriver());
        HomePage homePage = loginPage.ValidLogin(getDataParser().extractData("username"),
        getDataParser().extractData("password"));
    }

    [Test, Category("Login")]
    [Parallelizable(ParallelScope.Self)]
    public void loginWithInvalidUsernameAndValidPassword()
    {
        LoginPage loginPage = new LoginPage(getDriver());
        loginPage.loginWithInvalidCredentials(getDataParser().extractData("invalidUsername"),
        getDataParser().extractData("password"));
        if (getDataParser().extractData("expectedErrorTest").Equals(loginPage.getErrorText()))
        {
            Assert.Pass("Text message verified");
        }

        if (getDataParser().extractData("expectedMessageOnPage").Equals(loginPage.getErrorMessage()))
        {
            Assert.Pass("Text message verified");
        }
    }

    [Test, Category("Login")]
    [Parallelizable(ParallelScope.Self)]
    public void loginWithValidUsernameAndInvalidPassword()
    {
        LoginPage loginPage = new LoginPage(getDriver());
        loginPage.loginWithInvalidCredentials(getDataParser().extractData("username"),
        getDataParser().extractData("invalidPassword"));
        if (getDataParser().extractData("expectedErrorTest").Equals(loginPage.getErrorText()))
        {
            Assert.Pass("Text message verified");
        }
        else
            Assert.Fail("test failed");
        Console.WriteLine("Expected text " + getDataParser().extractData("expectedMessageOnPage"));
        Console.WriteLine("Actual text " + loginPage.getErrorMessage());

        if (getDataParser().extractData("expectedMessageOnPage").Equals(loginPage.getErrorMessage()))
        {
            Assert.Pass("Text message verified");
        }
    }

    [Test, Category("Login")]
    [Parallelizable(ParallelScope.Self)]
    public void loginWithInValidUsernameAndInvalidPassword()
    {
        LoginPage loginPage = new LoginPage(getDriver());
        loginPage.loginWithInvalidCredentials(getDataParser().extractData("invalidUsername"),
        getDataParser().extractData("invalidPassword"));
        if (getDataParser().extractData("expectedErrorTest").Equals(loginPage.getErrorText()))
        {
            Assert.Pass("Text message verified");
        }

        if (getDataParser().extractData("expectedMessageOnPage").Equals(loginPage.getErrorMessage()))
        {
            Assert.Pass("Text message verified");
        }
    }
}
