Playwright Page Object Model - Visual Studio Project

1. Extract this ZIP file.
2. Open Playwright_Page_Object_Model.csproj in Visual Studio.
3. Allow NuGet packages to restore.
4. Build the project.
5. Install Playwright Chromium from a terminal in the project folder:

   pwsh bin/Debug/net8.0/playwright.ps1 install chromium

6. Run the tests from Test Explorer or use:

   dotnet test

Important:
- data.json is kept in its original structure and values.
- The project copies data.json to the build output folder automatically.
- Test01 checks valid login.
- Test02 checks invalid login.
- Test03 completes login, adds three products, enters checkout information,
  and verifies the order confirmation.
- SauceDemo does not display the custom orderNumber value in data.json,
  so the test verifies the real confirmation message instead.

If Visual Studio does not have the .NET 8 SDK, install the .NET 8 SDK
or change TargetFramework in the .csproj to a framework installed on your PC.
