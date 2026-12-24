using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationLab.Tests;
using AutomationLab.Tests.Pages;
using AutomationLab.Tests.Base;


[TestFixture]
[Category("LoginTests")]
public class SauceTest : UiTestBase
{
   

    [Test]
    [Category("UITests")]
    public async Task LoginTest()
    {
        // Fill in the username and password fields

        LoginPage loginPage = new LoginPage(Page);
        await loginPage.WaitForLoginPage();
        await loginPage.Login("standard_user", "secret_sauce");
        await Expect(Page.GetByText("Products")).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("inventory"));
        
    }

}
