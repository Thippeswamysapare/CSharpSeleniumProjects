
using Bogus;
using NUnit.Framework;

namespace CShaprLearning;

public class RegisterNewuser : BaseUtilites
{

    [Test, Category("Regression")]
    public void registerUser()
    {
        LoginPage loginPage = new LoginPage(getDriver());
        getDriver().Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
        RegisterPage registerPage = loginPage.clickOnRegisterLink();
        var faker = new Faker();
        String firstName = faker.Name.FirstName();
        String lastName = faker.Name.LastName();
        registerPage.RegisterNewuser(firstName, lastName);
        Assert.That(registerPage.getWelComeMsg().Text.Contains("Welcome"));
        Assert.That(registerPage.getUserCreationSuccessfulMessage().Text.Contains("Your account was created successfully"));
    }
}