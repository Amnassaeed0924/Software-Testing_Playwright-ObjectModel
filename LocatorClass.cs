namespace Playwright_Page_Object_Model
{
    public static class LocatorClass
    {
        // Login page
        public const string UserName = "[data-test='username']";
        public const string Password = "[data-test='password']";
        public const string LoginButton = "[data-test='login-button']";
        public const string ExpectedProductText = "[data-test='title']";
        public const string ExpectedInvalidMessageText = "[data-test='error']";

        // Products and cart
        public const string Product1 = "[data-test='add-to-cart-sauce-labs-backpack']";
        public const string Product2 = "[data-test='add-to-cart-sauce-labs-bike-light']";
        public const string Product3 = "[data-test='add-to-cart-sauce-labs-bolt-t-shirt']";
        public const string CartLink = "[data-test='shopping-cart-link']";
        public const string CartBadge = "[data-test='shopping-cart-badge']";
        public const string CheckoutButton = "[data-test='checkout']";

        // Checkout: Your Information
        public const string FirstName = "[data-test='firstName']";
        public const string LastName = "[data-test='lastName']";
        public const string Zipcode = "[data-test='postalCode']";
        public const string ContinueButton = "[data-test='continue']";

        // Checkout overview and confirmation
        public const string FinishButton = "[data-test='finish']";
        public const string OrderConfirmation = "[data-test='complete-header']";
    }
}
