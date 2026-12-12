using Microsoft.Playwright;
using NUnit.Framework;

namespace Playwright_Page_Object_Model
{
    [TestFixture]
    public class Tests
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IPage? _page;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    SlowMo = 300
                });

            _page = await _browser.NewPageAsync();
        }

        [Test]
        public async Task Test01_ValidLogin()
        {
            var loginPage = new LoginPage(_page!);
            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();
        }

        [Test]
        public async Task Test02_InvalidLogin()
        {
            var loginPage = new LoginPage(_page!);
            await loginPage.NavigateToURL();
            await loginPage.InValidLogin();
        }

        [Test]
        public async Task Test03_CompleteCheckout()
        {
            var loginPage = new LoginPage(_page!);
            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();

            var productPage = new Product(_page!);
            await productPage.AddProductsToCart();
            await productPage.OpenCart();
            await productPage.ProceedToCheckout();

            var shipmentPage = new ShipmentPage(_page!);
            await shipmentPage.EnterShipmentInformation();
            await shipmentPage.ContinueToOverview();
            await shipmentPage.FinishOrder();
            await shipmentPage.VerifyOrderConfirmation();
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_browser != null)
                await _browser.CloseAsync();

            _playwright?.Dispose();
        }
    }
}
