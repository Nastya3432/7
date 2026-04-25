using System;
public class StockEventArgs : EventArgs
{
    public string Symbol { get; }
    public double Price { get; }
    public StockEventArgs(string symbol, double price)
    {
        Symbol = symbol;
        Price = price;
    }
}
public class StockMarket
{
    public event EventHandler<StockEventArgs> StockPriceUpdated;
    public void UpdatePrice(string symbol, double newPrice)
    {
        Console.WriteLine($"[Биржа]: Акция {symbol} изменилась. Новая цена: {newPrice}$");
        StockPriceUpdated?.Invoke(this, new StockEventArgs(symbol, newPrice));
    }
}
public class Investor
{
    public void AnalyzeData(object sender, StockEventArgs e)
    {
        if (e.Price < 150)
            Console.WriteLine($"[Инвестор]: Цена {e.Symbol} упала до {e.Price}. Покупаю!");
        else
            Console.WriteLine($"[Инвестор]: Цена {e.Symbol} слишком высока для покупки.");
    }
}
public class NewsPublisher
{
    public void PostNews(object sender, StockEventArgs e)
    {
        Console.WriteLine($"[Новости]: Срочно! Курс {e.Symbol} достиг отметки {e.Price}$.");
    }
}
public class MarketObserver
{
    public void SetupSubscription(StockMarket market, Investor investor, NewsPublisher news)
    {
        market.StockPriceUpdated += investor.AnalyzeData;
        market.StockPriceUpdated += news.PostNews;
        Console.WriteLine("[Система]: Подписки настроены успешно.\n");
    }
}
public class Program
{
    public static void Main()
    {
        StockMarket nyse = new StockMarket();
        Investor myInvestor = new Investor();
        NewsPublisher reuters = new NewsPublisher();
        MarketObserver observer = new MarketObserver();
        observer.SetupSubscription(nyse, myInvestor, reuters);
        nyse.UpdatePrice("AAPL", 145.50);
        Console.WriteLine();
        nyse.UpdatePrice("TSLA", 700.10);
    }
}
