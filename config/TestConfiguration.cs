using System;
using System.Configuration;

namespace TradingPlatformTests.Config
{
    public static class TestConfiguration
    {
        public static string BaseUrl => ConfigurationManager.AppSettings["BaseUrl"] ?? "https://trading-platform.example.com";
        public static string TestUsername => ConfigurationManager.AppSettings["TestUsername"] ?? "trader@example.com";
        public static string TestPassword => ConfigurationManager.AppSettings["TestPassword"] ?? "password123";
        public static string AdminUsername => ConfigurationManager.AppSettings["AdminUsername"] ?? "admin@trading.com";
        public static string AdminPassword => ConfigurationManager.AppSettings["AdminPassword"] ?? "admin123";
        
        public static TimeSpan DefaultTimeout => TimeSpan.FromSeconds(30);
        public static TimeSpan ImplicitWait => TimeSpan.FromSeconds(10);
        
        // Test data
        public static class TestSymbols
        {
            public const string Apple = "AAPL";
            public const string Microsoft = "MSFT";
            public const string Google = "GOOGL";
            public const string Tesla = "TSLA";
            public const string Nvidia = "NVDA";
        }
        
        public static class OrderTypes
        {
            public const string Market = "Market";
            public const string Limit = "Limit";
            public const string StopLoss = "Stop Loss";
            public const string StopLimit = "Stop Limit";
        }
        
        // Browser configuration
        public static bool IsHeadless => bool.Parse(ConfigurationManager.AppSettings["Headless"] ?? "false");
        public static string BrowserType => ConfigurationManager.AppSettings["Browser"] ?? "Chrome";
        
        // Environment settings
        public static string Environment => ConfigurationManager.AppSettings["Environment"] ?? "staging";
        public static bool TakeScreenshots => bool.Parse(ConfigurationManager.AppSettings["Screenshots"] ?? "true");
    }
}