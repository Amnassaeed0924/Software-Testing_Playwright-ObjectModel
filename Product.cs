using Microsoft.Playwright;
using NUnit.Framework;

namespace Playwright_Page_Object_Model
{
    public class Product
    {
        private readonly IPage _page;
        private readonly ILocator _product1;
        private readonly ILocator _cartLink;
        private readonly ILocator _cartBadge;
        private readonly ILocator _checkout;

        public Product(IPage page)
        {
            _page = page;
            _product1 = _page.Locator(LocatorClass.Product1);
            _cartLink = _page.Locator(LocatorClass.CartLink);
            _cartBadge = _page.Locator(LocatorClass.CartBadge);
            _checkout = _page.Locator(LocatorClass.CheckoutButton);
        }

        public async Task AddProductsToCart()
        {
            await _product1.ClickAsync();
            string count = await _cartBadge.InnerTextAsync();
            Assert.That(count, Is.EqualTo("1"));
        }

        public async Task OpenCart()
        {
            await _cartLink.ClickAsync();
            await _page.WaitForURLAsync("**/cart.html");
        }

        public async Task ProceedToCheckout()
        {
            await _checkout.ClickAsync();
            await _page.WaitForURLAsync("**/checkout-step-one.html");
        }
    }
}
