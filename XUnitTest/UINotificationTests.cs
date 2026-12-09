//using OpenQA.Selenium;
//using OpenQA.Selenium.Edge;
//using OpenQA.Selenium.Support.UI;

//namespace TemperaturStyring.Tests;

//public class UINotificationTests
//{
//    private const string BaseUrl = "https://localhost:7055";
//    private const string TestEmail = "test@example.com";
//    private const string TestPassword = "Password123!";

//    [Fact]
//    public void ClickingWindowButtonKeepsOnlyTheTwoNewestStueNotifications()
//    {
//        EdgeOptions options = new();
//        // Run Edge visibly so the page can be inspected while the test runs.
//        // options.AddArgument("--headless=new");
//        options.AddArgument("--start-maximized");
//        options.AddArgument("--window-size=1280,800");
//        options.AcceptInsecureCertificates = true;

//        using IWebDriver driver = new EdgeDriver(options);
//        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(30));

//        driver.Navigate().GoToUrl($"{BaseUrl}/Index.html");

//        driver.FindElement(By.Id("email")).SendKeys(TestEmail);
//        driver.FindElement(By.Id("password")).SendKeys(TestPassword);
//        driver.FindElement(By.CssSelector("#loginForm button[type='submit']")).Click();

//        wait.Until(currentDriver =>
//            currentDriver.Url.Contains("FrontPage", StringComparison.OrdinalIgnoreCase));

//        driver.Navigate().GoToUrl($"{BaseUrl}/frontpage");

//        IWebElement button = FindEnabledWindowButton(driver, wait);
//        bool closesFirst = button.Text.Contains(
//            "Simulér, at vinduet lukkes",
//            StringComparison.OrdinalIgnoreCase);

//        string stateAfterFirstClick = closesFirst ? "åbnes" : "lukkes";
//        string stateAfterSecondClick = closesFirst ? "lukkes" : "åbnes";

//        Assert.Contains("Simulér, at vinduet ", button.Text);

//        button.Click();
//        button = FindEnabledWindowButton(driver, wait);
//        Assert.Contains($"Simulér, at vinduet {stateAfterFirstClick}", button.Text);

//        button.Click();
//        button = FindEnabledWindowButton(driver, wait);
//        Assert.Contains($"Simulér, at vinduet {stateAfterSecondClick}", button.Text);

//        button.Click();

//        By notificationLocator = By.XPath(
//            "//section[contains(@class, 'notification-room') "
//            + "and .//h3[normalize-space()='Stue']]"
//            + "//li[contains(@class, 'notification-item')]");

//        IReadOnlyCollection<IWebElement> notifications = wait.Until(currentDriver =>
//        {
//            IReadOnlyCollection<IWebElement> items = currentDriver.FindElements(notificationLocator);

//            return items.Count == 2 ? items : null;
//        });

//        Assert.Equal(2, notifications.Count);

//        IWebElement roomHeading = driver.FindElement(
//            By.XPath(
//                "//section[contains(@class, 'notification-room') "
//                + "and .//h3[normalize-space()='Stue']]//h3"));

//        Assert.Equal("Stue", roomHeading.Text);
//        ((IJavaScriptExecutor)driver).ExecuteScript(
//            "arguments[0].scrollIntoView({block: 'center'});", roomHeading);

//        notifications = driver.FindElements(notificationLocator);

//        foreach (IWebElement notification in notifications)
//        {
//            IWebElement time = notification.FindElement(By.TagName("time"));

//            Assert.False(string.IsNullOrWhiteSpace(time.Text));
//            Assert.True(DateTimeOffset.TryParse(
//                time.GetAttribute("datetime"),
//                out _));
//        }

//        string newestAction = closesFirst
//            ? "Vinduet blev lukket."
//            : "Vinduet blev åbnet.";
//        string olderAction = closesFirst
//            ? "Vinduet blev åbnet."
//            : "Vinduet blev lukket.";

//        notifications = driver.FindElements(notificationLocator);
//        Assert.Contains(newestAction, notifications.First().Text);
//        Assert.Contains(olderAction, notifications.ElementAt(1).Text);

//        Thread.Sleep(5000);
//    }

//    private static IWebElement FindEnabledWindowButton(
//        IWebDriver driver,
//        WebDriverWait wait)
//    {
//        return wait.Until(currentDriver =>
//        {
//            IWebElement? element = currentDriver
//                .FindElements(By.Id("us04-simulate-window"))
//                .FirstOrDefault();

//            return element is { Displayed: true, Enabled: true }
//                ? element
//                : null;
//        });
//    }
//}
