using System;

namespace IndependentWork20;

// ==========================================
// 1. ПАТЕРН STRATEGY (Варіант 18: Обробка завдань)
// ==========================================

/// <summary>
/// Інтерфейс стратегії обробки даних про завдання.
/// </summary>
public interface IDataProcessorStrategy
{
    void Process(string data);
}

/// <summary>
/// Стратегія: Створення нового завдання.
/// </summary>
public class CreateTaskStrategy : IDataProcessorStrategy
{
    public void Process(string data)
    {
        Console.WriteLine($"[Strategy] Створення завдання: Нова задача \"{data}\" успішно додана в беклог.");
    }
}

/// <summary>
/// Стратегія: Виконання/Закриття завдання.
/// </summary>
public class CompleteTaskStrategy : IDataProcessorStrategy
{
    public void Process(string data)
    {
        Console.WriteLine($"[Strategy] Виконання завдання: Задача \"{data}\" маркована як [Виконано].");
    }
}

/// <summary>
/// Стратегія: Призначення виконавця на завдання.
/// </summary>
public class AssignTaskStrategy : IDataProcessorStrategy
{
    public void Process(string data)
    {
        Console.WriteLine($"[Strategy] Призначення завдання: Задачу \"{data}\" передано в роботу виконавцю.");
    }
}

/// <summary>
/// Контекст, який використовує обрану стратегію обробки даних.
/// </summary>
public class DataContext
{
    private IDataProcessorStrategy _strategy;

    public DataContext(IDataProcessorStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void SetStrategy(IDataProcessorStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void ExecuteProcessing(string data)
    {
        _strategy.Process(data);
    }
}

// ==========================================
// 2. ПАТЕРН OBSERVER (Через події C#)
// ==========================================

/// <summary>
/// Суб'єкт (Subject) — видавець подій про оброблені дані.
/// </summary>
public class DataPublisher
{
    // Подія вбудованого механізму C# для реалізації патерну Observer
    public event Action<string>? DataProcessed;

    public void PublishDataProcessed(string data)
    {
        // Перевіряємо, чи є підписники, і викликаємо подію
        DataProcessed?.Invoke(data);
    }
}

/// <summary>
/// Спостерігач: Оновлення інтерактивної дошки завдань.
/// </summary>
public class TaskBoardObserver
{
    public void OnDataProcessed(string data)
    {
        Console.WriteLine($"[Observer -> TaskBoard] Інформаційне табло оновлено для задачі: \"{data}\"");
    }
}

/// <summary>
/// Спостерігач: Центр сповіщень користувачів.
/// </summary>
public class NotificationObserver
{
    public void OnDataProcessed(string data)
    {
        Console.WriteLine($"[Observer -> Notifications] Надіслано Push-сповіщення: Статус задачі \"{data}\" змінився.");
    }
}

// ==========================================
// 3. ГОЛОВНИЙ КЛІЄНТСЬКИЙ КОД
// ==========================================

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Система обробки завдань (Strategy + Observer) ===\n");

        // 1. Ініціалізація видавця (Subject) та контексту (Context)
        var publisher = new DataPublisher();
        
        // Початкова стратегія — створення завдання
        var context = new DataContext(new CreateTaskStrategy());

        // 2. Створення спостерігачів (Observers)
        var board = new TaskBoardObserver();
        var notifier = new NotificationObserver();

        // 3. Підписка спостерігачів на подію (Observer Pattern)
        publisher.DataProcessed += board.OnDataProcessed;
        publisher.DataProcessed += notifier.OnDataProcessed;

        // --- Подія 1: Створення задачі ---
        string task1 = "Написати тести для PetHaven";
        Console.WriteLine($"--- Дія 1: Реєстрація задачі ---");
        context.ExecuteProcessing(task1);
        publisher.PublishDataProcessed(task1); // Автоматичне сповіщення
        Console.WriteLine();

        // --- Дія 2: Зміна стратегії на Призначення задачі ---
        Console.WriteLine($"--- Дія 2: Призначення виконавця ---");
        context.SetStrategy(new AssignTaskStrategy());
        context.ExecuteProcessing(task1);
        publisher.PublishDataProcessed(task1);
        Console.WriteLine();

        // --- Дія 3: Зміна стратегії на Виконання задачі ---
        Console.WriteLine($"--- Дія 3: Закриття задачі ---");
        context.SetStrategy(new CompleteTaskStrategy());
        context.ExecuteProcessing(task1);
        publisher.PublishDataProcessed(task1);
        Console.WriteLine();

        Console.WriteLine("=== Роботу демонстраційного сценарію завершено ===");
    }
}