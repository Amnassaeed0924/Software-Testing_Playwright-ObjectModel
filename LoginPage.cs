using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Playwright_Page_Object_Model
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly ILocator _userName;
        private readonly ILocator _password;
        private readonly ILocator _loginButton;

        public LoginPage(IPage page)
        {
            _page = page;
            _userName = _page.Locator(LocatorClass.UserName);
            _password = _page.Locator(LocatorClass.Password);
            _loginButton = _page.Locator(LocatorClass.LoginButton);
        }

        private static JObject ReadData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "data.json");
            if (!File.Exists(path))
                throw new FileNotFoundException(
                    $"data.json was not found at: {path}. Make sure it is in the project and copied to output.");
            return JObject.Parse(File.ReadAllText(path));
        }

        public async Task NavigateToURL()
        {
            JObject data = ReadData();
            await _page.GotoAsync(data["url"]!.ToString());
        }

        public async Task ValidLogin()
        {
            JObject data = ReadData();

            await _userName.FillAsync(data["username"]!.ToString());
            await _password.FillAsync(data["password"]!.ToString());
            await _loginButton.ClickAsync();

            await _page.Locator(LocatorClass.ExpectedProductText).WaitForAsync();

            string actualText = await _page.Locator(LocatorClass.ExpectedProductText).InnerTextAsync();
            Assert.That(actualText, Is.EqualTo(data["producttext"]!.ToString()));

            await SaveScreenshot("SuccessfulLogin.png");
        }

        public async Task InValidLogin()
        {
            JObject data = ReadData();

            await _userName.FillAsync(data["username"]!.ToString());
            await _password.FillAsync(data["invalidpassword"]!.ToString());
            await _loginButton.ClickAsync();

            await _page.Locator(LocatorClass.ExpectedInvalidMessageText).WaitForAsync();

            string actualMessage = await _page.Locator(LocatorClass.ExpectedInvalidMessageText).InnerTextAsync();
            Assert.That(actualMessage, Is.EqualTo(data["invaliderrormessage"]!.ToString()));

            await SaveScreenshot("InvalidLogin.png");
        }

        private async Task SaveScreenshot(string fileName)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(folder);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(folder, fileName),
                FullPage = true
            });
        }
    }
}
