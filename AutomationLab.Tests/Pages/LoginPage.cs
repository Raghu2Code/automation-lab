using System.Threading.Tasks;
using Microsoft.Playwright;

namespace AutomationLab.Tests.Pages;

public class LoginPage
{
  private readonly IPage _page;
  private readonly ILocator _loginButton, _userNameInput, _passwordInput;

  public LoginPage(IPage page)
  {
    _page = page;
    _loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    _userNameInput = _page.GetByPlaceholder("Username");
    _passwordInput = _page.GetByPlaceholder("Password");
  }

  public async Task WaitForLoginPage()
  {
    await _loginButton.WaitForAsync();
  }

  public async Task Login(string username, string password)
  {
    await _userNameInput.FillAsync(username);
    await _passwordInput.FillAsync(password);
    await _loginButton.ClickAsync();
  }

}
