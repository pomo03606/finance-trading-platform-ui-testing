using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TradingPlatformTests
{
    [TestFixture]
    public class TradingWorkflowTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        
        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl("https://trading-platform.example.com");
        }
        
        [Test]
        public void ShouldPlaceMarketOrder()
        {
            // Login
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            // Navigate to trading
            wait.Until(d => d.FindElement(By.Id("trade-button"))).Click();
            
            // Place market order
            driver.FindElement(By.Id("symbol-input")).SendKeys("AAPL");
            driver.FindElement(By.Id("quantity")).SendKeys("100");
            new SelectElement(driver.FindElement(By.Id("order-type"))).SelectByText("Market");
            driver.FindElement(By.Id("buy-button")).Click();
            
            // Verify order confirmation
            Assert.That(driver.FindElement(By.Id("order-status")).Text, Contains.Substring("Order Submitted"));
        }
        
        [Test]
        public void ShouldViewRealTimeQuotes()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("watchlist"))).Click();
            
            var priceElement = driver.FindElement(By.CssSelector("[data-symbol='AAPL'] .price"));
            Assert.That(priceElement.Text, Is.Not.Empty);
            
            var timestampElement = driver.FindElement(By.CssSelector("[data-symbol='AAPL'] .timestamp"));
            Assert.That(timestampElement.Text, Contains.Substring("2025"));
        }
        
        [Test]
        public void ShouldSetStopLossOrder()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("trade-button"))).Click();
            
            driver.FindElement(By.Id("symbol-input")).SendKeys("MSFT");
            driver.FindElement(By.Id("quantity")).SendKeys("50");
            new SelectElement(driver.FindElement(By.Id("order-type"))).SelectByText("Stop Loss");
            driver.FindElement(By.Id("stop-price")).SendKeys("300.00");
            driver.FindElement(By.Id("sell-button")).Click();
            
            Assert.That(driver.FindElement(By.Id("order-confirmation")).Text, Contains.Substring("Stop Loss Order"));
        }
        
        [Test] 
        public void ShouldViewTradingHistory()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("history-tab"))).Click();
            
            var historyTable = driver.FindElement(By.Id("trade-history-table"));
            var rows = historyTable.FindElements(By.TagName("tr"));
            
            Assert.That(rows.Count, Is.GreaterThan(1));
        }
        
        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
        }
    }
}