using System;
using System.Collections.Generic;
using System.Threading;

namespace IndependentWork23;

// ==========================================
// 1. ПАТЕРН ADAPTER (Адаптація застарілого CSV)
// ==========================================

public interface IDataSource
{
    IEnumerable<string> GetData();
}

// Adaptee: Клас з несумісним інтерфейсом
public class CsvDataReader
{
    public string ReadCsv(string filePath)
    {
        return $"id,name;1,PetHavenTask;2,AnalyticsReport (з файлу {filePath})";
    }
}

// Adapter: Приводить ReadCsv до інтерфейсу IDataSource
public class CsvDataAdapter : IDataSource
{
    private readonly CsvDataReader _csvReader;
    private readonly string _filePath;

    public CsvDataAdapter(CsvDataReader csvReader, string filePath)
    {
        _csvReader = csvReader ?? throw new ArgumentNullException(nameof(csvReader));
        _filePath = filePath;
    }

    public IEnumerable<string> GetData()
    {
        string rawData = _csvReader.ReadCsv(_filePath);
        // Імітуємо парсинг рядків
        return rawData.Split(';');
    }
}

// ==========================================
// 2. ПАТЕРН FACADE (Спрощення роботи з БД)
// ==========================================

public class DatabaseConnector
{
    public void Connect() => Console.WriteLine("[Subsystem] З'єднання з базою даних встановлено.");
}

public class QueryBuilder
{
    public string BuildQuery(string table) => $"SELECT * FROM {table} WHERE Active = 1";
}

// Facade: Спрощує виклики для клієнта
public class DataQueryFacade
{
    private readonly DatabaseConnector _connector;
    private readonly QueryBuilder _queryBuilder;

    public DataQueryFacade()
    {
        _connector = new DatabaseConnector();
        _queryBuilder = new QueryBuilder();
    }

    public void ExecuteQuery(string tableName)
    {
        Console.WriteLine($"[Facade] Старт спрощеного сценарію для таблиці: {tableName}");
        _connector.Connect();
        string query = _queryBuilder.BuildQuery(tableName);
        Console.WriteLine($"[Subsystem] Виконання згенерованого запиту: \"{query}\"");
        Console.WriteLine("[Facade] Отримано результуючий набір даних з БД.");
    }
}

// ==========================================
// 3. ПАТЕРН PROXY (Rate Limiting / Обмеження частоти запитів)
// ==========================================

public interface IDataProvider
{
    string GetData(string endpoint);
}

// RealSubject: Важкий віддалений сервіс
public class RealDataProvider : IDataProvider
{
    public string GetData(string endpoint)
    {
        return $"[Real Server] Свіжі дані з віддаленого шлюзу '{endpoint}'";
    }
}

// Proxy: Контролює ліміт запитів (Rate Limiting за часом)
public class RateLimitDataProviderProxy : IDataProvider
{
    private readonly IDataProvider _realProvider;
    private DateTime _lastRequestTime = DateTime.MinValue;
    private readonly TimeSpan _minInterval = TimeSpan.FromSeconds(2); // Ліміт: 1 запит на 2 секунди

    public RateLimitDataProviderProxy(IDataProvider realProvider)
    {
        _realProvider = realProvider ?? throw new ArgumentNullException(nameof(realProvider));
    }

    public string GetData(string endpoint)
    {
        var now = DateTime.Now;
        if ((now - _lastRequestTime) < _minInterval)
        {
            return $"[Proxy Denied] Помилка 429: Занадто багато запитів! Зачекайте {(_minInterval - (now - _lastRequestTime)).TotalSeconds:F1} сек.";
        }

        _lastRequestTime = now;
        return _realProvider.GetData(endpoint);
    }
}

// ==========================================
// 4. ТОЧКА ВХОДУ (Клієнтський демонстраційний сценарій)
// ==========================================

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Інтеграційний архітектурний каркас (Lab 23) ===\n");

        // --- 1. Тест патерну ADAPTER ---
        Console.WriteLine("--- 1. Тестування патерну ADAPTER ---");
        CsvDataReader oldReader = new CsvDataReader();
        IDataSource adaptedSource = new CsvDataAdapter(oldReader, "tasks.csv");
        
        Console.WriteLine("Клієнт читає дані через адаптований інтерфейс:");
        foreach (var line in adaptedSource.GetData())
        {
            Console.WriteLine($"  -> Отримано рядок: {line}");
        }
        Console.WriteLine();

        // --- 2. Тест патерну FACADE ---
        Console.WriteLine("--- 2. Тестування патерну FACADE ---");
        DataQueryFacade dbFacade = new DataQueryFacade();
        dbFacade.ExecuteQuery("PetHavenBookings");
        Console.WriteLine();

        // --- 3. Тест патерну PROXY ---
        Console.WriteLine("--- 3. Тестування патерну PROXY (Rate Limiter) ---");
        IDataProvider realService = new RealDataProvider();
        IDataProvider secureProxy = new RateLimitDataProviderProxy(realService);

        Console.WriteLine("Спроба №1 (Успішна):");
        Console.WriteLine(secureProxy.GetData("/api/v1/analytics"));

        Console.WriteLine("\nСпроба №2 (Миттєва - має заблокуватися лімітом):");
        Console.WriteLine(secureProxy.GetData("/api/v1/analytics"));

        Console.WriteLine("\nЗасинаємо на 2 секунди для відновлення лімітів...");
        Thread.Sleep(2100);

        Console.WriteLine("\nСпроба №3 (Після паузи - Успішна):");
        Console.WriteLine(secureProxy.GetData("/api/v1/analytics"));
        Console.WriteLine();

        Console.WriteLine("=== Всі три архітектурні патерни успішно продемонстровано ===");
    }
}