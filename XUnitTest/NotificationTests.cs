using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TemperaturStyring.Tests;

public class NotificationTests
{
    [Fact]
    public void ClickingWindowButtonKeepsOnlyTheTwoNewestStueNotifications()
    {
        ChromeOptions options = new();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1280,800");

        using IWebDriver driver = new ChromeDriver(options);
        WebDriverWait wait = new(driver, TimeSpan.FromSeconds(10));

        driver.Navigate().GoToUrl("http://localhost:5295/FrontPage.html");

        ClickWindowButton(driver, wait);
        ClickWindowButton(driver, wait);
        ClickWindowButton(driver, wait);

        IReadOnlyCollection<IWebElement> notifications = wait.Until(currentDriver =>
        {
            IReadOnlyCollection<IWebElement> items = currentDriver.FindElements(
                By.XPath(
                    "//section[contains(@class, 'notification-room') "
                    + "and .//h3[normalize-space()='Stue']]"
                    + "//li[contains(@class, 'notification-item')]"));

            return items.Count == 2 ? items : null;
        });

        Assert.Equal(2, notifications.Count);
        Assert.Contains("Vinduet blev åbnet.", notifications.First().Text);
        Assert.Contains("Vinduet blev lukket.", notifications.ElementAt(1).Text);
    }

    private static void ClickWindowButton(
        IWebDriver driver,
        WebDriverWait wait)
    {
        IWebElement button = wait.Until(currentDriver =>
        {
            IWebElement? element = currentDriver
                .FindElements(By.Id("us04-simulate-window"))
                .FirstOrDefault();

            return element is { Displayed: true, Enabled: true }
                ? element
                : null;
        });

        button.Click();
    }
}
