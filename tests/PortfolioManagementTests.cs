using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TradingPlatformTests
{
    [TestFixture]
    public class PortfolioManagementTests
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
        public void ShouldViewPortfolioSummary()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("portfolio-tab"))).Click();
            
            var totalValue = driver.FindElement(By.Id("total-portfolio-value"));
            var dayChange = driver.FindElement(By.Id("day-change"));
            var totalGainLoss = driver.FindElement(By.Id("total-gain-loss"));
            
            Assert.That(totalValue.Text, Is.Not.Empty);
            Assert.That(dayChange.Text, Does.Match(@"[+-]?\$[\d,]+\.[\d]{2}"));
        }
        
        [Test]
        public void ShouldViewHoldings()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("portfolio-tab"))).Click();
            driver.FindElement(By.Id("holdings-subtab")).Click();
            
            var holdingsTable = driver.FindElement(By.Id("holdings-table"));
            var holdings = holdingsTable.FindElements(By.CssSelector("tbody tr"));
            
            Assert.That(holdings.Count, Is.GreaterThan(0));
            
            foreach (var holding in holdings)
            {
                var symbol = holding.FindElement(By.CssSelector(".symbol"));
                var quantity = holding.FindElement(By.CssSelector(".quantity"));
                
                Assert.That(symbol.Text, Is.Not.Empty);
                Assert.That(quantity.Text, Does.Match(@"\d+"));
            }
        }
        
        [Test]
        public void ShouldGeneratePerformanceReport()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("portfolio-tab"))).Click();
            driver.FindElement(By.Id("reports-subtab")).Click();
            
            new SelectElement(driver.FindElement(By.Id("report-period"))).SelectByText("Last 30 Days");
            driver.FindElement(By.Id("generate-report")).Click();
            
            wait.Until(d => d.FindElement(By.Id("performance-chart")).Displayed);
            
            var reportData = driver.FindElement(By.Id("report-summary"));
            Assert.That(reportData.Text, Contains.Substring("Return"));
        }
        
        [Test]
        public void ShouldSetPortfolioAlerts()
        {
            driver.FindElement(By.Id("username")).SendKeys("trader@example.com");
            driver.FindElement(By.Id("password")).SendKeys("password123");
            driver.FindElement(By.Id("login-button")).Click();
            
            wait.Until(d => d.FindElement(By.Id("portfolio-tab"))).Click();
            driver.FindElement(By.Id("alerts-subtab")).Click();
            
            driver.FindElement(By.Id("new-alert")).Click();
            new SelectElement(driver.FindElement(By.Id("alert-type"))).SelectByText("Portfolio Value");
            driver.FindElement(By.Id("threshold-value")).SendKeys("100000");
            driver.FindElement(By.Id("save-alert")).Click();
            
            Assert.That(driver.FindElement(By.Id("alert-saved")).Text, Contains.Substring("Alert created"));
        }
        
        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
        }
    }
}