using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;



namespace Countdown_Game_UI_Tests;

[TestClass]
public class MainMenuTests
{
    private const string WinAppDriverUrl = "http://127.0.0.1:4723";
    private static WindowsDriver<WindowsElement>? session;
    private static WebDriverWait? wait;

    [ClassInitialize]
    public static void Setup(TestContext context)
    {
        AppiumOptions options = new();
        options.AddAdditionalCapability("app", "266a4b00-9a34-42c6-8229-7662047397b7_9pc4ezq4rpv7w!App");
        options.AddAdditionalCapability("deviceName", "WindowsPC");

        session = new WindowsDriver<WindowsElement>(new Uri(WinAppDriverUrl), options);
        wait = new WebDriverWait(session, TimeSpan.FromSeconds(5));
    }
    
    [TestMethod]
    public void MainMenu_LoadsSuccessfully()
    {
        IWebElement playButton = wait.Until(ExpectedConditions.ElementExists(MobileBy.AccessibilityId("PlayLettersRound")));
        IWebElement quitButton = wait.Until(ExpectedConditions.ElementExists(MobileBy.AccessibilityId("QuitButton")));

        Assert.IsTrue(playButton.Displayed);
        Assert.IsTrue(quitButton.Displayed);
    }
    [TestMethod]
    public void ClickingPlayLettersRound_LoadsLetterSelectionPage()
    {
        var playButton = wait.Until(ExpectedConditions.ElementToBeClickable(MobileBy.AccessibilityId("PlayLettersRound")));
        playButton.Click();

        var letterGrid = wait.Until(ExpectedConditions.ElementExists(MobileBy.AccessibilityId("LetterGrid")));
        Assert.IsTrue(letterGrid.Displayed);
    }
    [TestMethod]
    public void ClickingQuitButton_ClosesApp()
    {
        var quitButton = wait.Until(ExpectedConditions.ElementToBeClickable(MobileBy.AccessibilityId("QuitButton")));
        quitButton.Click();

        // Wait briefly and assert session is no longer valid
        Thread.Sleep(1000);
        Assert.ThrowsExactly<WebDriverException>(() =>
        {
            string _ = session.CurrentWindowHandle;
        });

    }

}
