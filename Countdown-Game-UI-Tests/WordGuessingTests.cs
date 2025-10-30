using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;


namespace Countdown_Game_UI_Tests;

//[TestClass]
//public class WordGuessingUITests
//{
//    private const string AppId = "YourAppPackage!App"; // Or exe path for unpackaged
//    private const string WinAppDriverUrl = "http://127.0.0.1:4723";
//    private static WindowsDriver<WindowsElement>? session;

//    [ClassInitialize]
//    public static void Setup(TestContext context)
//    {
//        AppiumOptions options = new();
//        options.AddAdditionalCapability("app", "266a4b00-9a34-42c6-8229-7662047397b7_9pc4ezq4rpv7w!App");
//        options.AddAdditionalCapability("deviceName", "WindowsPC");

//        session = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723"), options);

//        Assert.IsNotNull(session);
//    }

//    [TestMethod]
//    public void SubmitWord_AddsToGuessedList()
//    {
//        var wordBox = session.FindElementByAccessibilityId("WordEntryBox");
//        var submitButton = session.FindElementByAccessibilityId("SubmitButton");
//        var guessedList = session.FindElementByAccessibilityId("GuessedWordsList");

//        wordBox.Clear();
//        wordBox.SendKeys("example");

//        submitButton.Click();

//        var guessedItems = guessedList.FindElementsByClassName("ListViewItem");
//        bool found = false;
//        foreach (var item in guessedItems)
//        {
//            if (item.Text.Contains("example"))
//            {
//                found = true;
//                break;
//            }
//        }

//        Assert.IsTrue(found, "Submitted word should appear in guessed list.");
//    }

//    [ClassCleanup]
//    public static void TearDown()
//    {
//        session?.Quit();
//    }
//}


