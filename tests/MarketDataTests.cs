using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TradingPlatformTests
{
    [TestFixture]
    public class MarketDataTests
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
        public void ShouldDisplayLiveMarketData()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("market-data-tab"))).Click();
            
            var priceElements = driver.FindElements(By.CssSelector(".stock-price"));
            Assert.That(priceElements.Count, Is.GreaterThan(0));
            
            var firstPrice = priceElements[0];
            Assert.That(firstPrice.Text, Does.Match(@"\$[\d,]+\.[\d]{2}"));
        }
        
        [Test]
        public void ShouldSearchSymbols()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("symbol-search"))).SendKeys("TSLA");
            
            wait.Until(d => d.FindElement(By.CssSelector(".search-result")).Displayed);
            
            var searchResults = driver.FindElements(By.CssSelector(".search-result"));
            Assert.That(searchResults.Count, Is.GreaterThan(0));
            Assert.That(searchResults[0].Text, Contains.Substring("TSLA"));
        }
        
        [Test]
        public void ShouldViewStockChart()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("symbol-search"))).SendKeys("AAPL");
            wait.Until(d => d.FindElement(By.CssSelector(".search-result"))).Click();
            
            wait.Until(d => d.FindElement(By.Id("price-chart")).Displayed);
            
            var chartContainer = driver.FindElement(By.Id("price-chart"));
            Assert.That(chartContainer.Displayed, Is.True);
            
            // Test different time frames
            driver.FindElement(By.CssSelector("[data-timeframe='1D']")).Click();
            driver.FindElement(By.CssSelector("[data-timeframe='1W']")).Click();
            driver.FindElement(By.CssSelector("[data-timeframe='1M']")).Click();
        }
        
        [Test]
        public void ShouldAddToWatchlist()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("symbol-search"))).SendKeys("NVDA");
            wait.Until(d => d.FindElement(By.CssSelector(".search-result"))).Click();
            
            driver.FindElement(By.Id("add-to-watchlist")).Click();
            
            wait.Until(d => d.FindElement(By.Id("watchlist-tab"))).Click();
            
            var watchlistItems = driver.FindElements(By.CssSelector(".watchlist-item"));
            var nvdaItem = watchlistItems.FirstOrDefault(item => item.Text.Contains("NVDA"));
            
            Assert.That(nvdaItem, Is.Not.Null);
        }
        
        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
        }
    }
}