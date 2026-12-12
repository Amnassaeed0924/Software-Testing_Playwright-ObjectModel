using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Playwright_Page_Object_Model
{
    public class ShipmentPage
    {
        private readonly IPage _page;
        private readonly ILocator _firstName;
        private readonly ILocator _lastName;
        private readonly ILocator _zipcode;
        private readonly ILocator _continueButton;
        private readonly ILocator _finishButton;
        private readonly ILocator _orderConfirmation;

        public ShipmentPage(IPage page)
        {
            _page = page;
            _firstName = _page.Locator(LocatorClass.FirstName);
            _lastName = _page.Locator(LocatorClass.LastName);
            _zipcode = _page.Locator(LocatorClass.Zipcode);
            _continueButton = _page.Locator(LocatorClass.ContinueButton);
            _finishButton = _page.Locator(LocatorClass.FinishButton);
            _orderConfirmation = _page.Locator(LocatorClass.OrderConfirmation);
        }

        private static JObject ReadData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "data.json");
            if (!File.Exists(path))
                throw new FileNotFoundException($"data.json was not found at: {path}");
            return JObject.Parse(File.ReadAllText(path));
        }

        public async Task EnterShipmentInformation()
        {
            JObject data = ReadData();

            await _firstName.FillAsync(data["firstname"]!.ToString());
            await _lastName.FillAsync(data["lastname"]!.ToString());
            await _zipcode.FillAsync(data["zipcode"]!.ToString());
        }

        public async Task ContinueToOverview()
        {
            await _continueButton.ClickAsync();
            await _page.WaitForURLAsync("**/checkout-step-two.html");
        }

        public async Task FinishOrder()
        {
            await _finishButton.ClickAsync();
            await _page.WaitForURLAsync("**/checkout-complete.html");
        }

        public async Task VerifyOrderConfirmation()
        {
            JObject data = ReadData();

            await _orderConfirmation.WaitForAsync();
            string actualMessage = await _orderConfirmation.InnerTextAsync();
            string expectedMessage = data["orderconfirmationtext"]!.ToString();

            Assert.That(actualMessage, Is.EqualTo(expectedMessage));

            string folder = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(folder);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(folder, "OrderConfirmation.png"),
                FullPage = true
            });
        }
    }
}
