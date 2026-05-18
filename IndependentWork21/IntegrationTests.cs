using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Moq;

namespace IndependentWork21;

// =========================================================================
// 1. ОБ'ЄДНАНА СИСТЕМА ПАТЕРНІВ (Factory + Singleton + Strategy + Observer)
// =========================================================================

public interface ITaskTracker { void Track(string action, string taskName); }

public class GoogleTaskTracker : ITaskTracker 
{
    public void Track(string action, string taskName) => Console.WriteLine($"[GA] {action}: {taskName}");
}
public class LocalTaskTracker : ITaskTracker 
{
    public void Track(string action, string taskName) => Console.WriteLine($"[Local] {action}: {taskName}");
}

public abstract class TrackerFactory 
{
    public abstract ITaskTracker CreateTracker();
}
public class GoogleTrackerFactory : TrackerFactory { public override ITaskTracker CreateTracker() => new GoogleTaskTracker(); }
public class LocalTrackerFactory : TrackerFactory { public override ITaskTracker CreateTracker() => new LocalTaskTracker(); }

// SINGLETON: Центр управління аналітикою
public class AnalyticsManager
{
    private static AnalyticsManager? _instance;
    private static readonly object _lock = new();
    private TrackerFactory? _factory;

    private AnalyticsManager() { }

    public static AnalyticsManager Instance
    {
        get
        {
            lock (_lock) { return _instance ??= new AnalyticsManager(); }
        }
    }

    public void Reset() => _factory = null; // Потрібно для ізоляції тестів

    public void SetFactory(TrackerFactory factory) => _factory = factory;

    public void NotifyTracking(string action, string taskName)
    {
        if (_factory == null) throw new InvalidOperationException("Фабрику аналітики не встановлено!");
        var tracker = _factory.CreateTracker();
        tracker.Track(action, taskName);
    }
}

// STRATEGY & OBSERVER: Контекст обробки завдань з подіями
public interface ITaskStrategy { string GetActionName(); }
public class CreateTaskStrategy : ITaskStrategy { public string GetActionName() => "Створення"; }
public class CompleteTaskStrategy : ITaskStrategy { public string GetActionName() => "Виконання"; }

public class TaskContext
{
    private ITaskStrategy _strategy;
    public event Action<string, string>? OnTaskProcessed; // Observer

    public TaskContext(ITaskStrategy strategy) => _strategy = strategy;

    public void SetStrategy(ITaskStrategy strategy) => _strategy = strategy;

    public void ProcessTask(string taskName)
    {
        if (string.IsNullOrWhiteSpace(taskName)) throw new ArgumentException("Назва завдання не може бути порожньою.");
        
        string action = _strategy.GetActionName();
        // Сповіщаємо обсерверів
        OnTaskProcessed?.Invoke(action, taskName);
    }
}

// =========================================================================
// 2. ІНТЕГРАЦІЙНІ ТЕСТИ (3 Позитивні + 2 Негативні сценарії)
// =========================================================================

public class TaskSystemIntegrationTests : IDisposable
{
    public TaskSystemIntegrationTests()
    {
        AnalyticsManager.Instance.Reset(); // Очищення стану перед кожним тестом
    }

    public void Dispose() => AnalyticsManager.Instance.Reset();

    // --- ПОЗИТИВНІ СЦЕНАРІЇ ---

    [Fact]
    public void Scenario1_FullSuccess_GoogleAnalytics_CreateTask()
    {
        // Arrange
        var mockTracker = new Mock<ITaskTracker>();
        var mockFactory = new Mock<TrackerFactory>();
        mockFactory.Setup(f => f.CreateTracker()).Returns(mockTracker.Object);

        var analytics = AnalyticsManager.Instance;
        analytics.SetFactory(mockFactory.Object);

        var context = new TaskContext(new CreateTaskStrategy());
        
        // Зв'язуємо патерн Observer із Singleton-аналітикою
        context.OnTaskProcessed += (action, name) => analytics.NotifyTracking(action, name);

        // Act
        context.ProcessTask("Тести для Самостійної 21");

        // Assert
        mockFactory.Verify(f => f.CreateTracker(), Times.Once, "Фабрика повинна створити трекер один раз");
        mockTracker.Verify(t => t.Track("Створення", "Тести для Самостійної 21"), Times.Once, "Обсервер мав викликати трекінг події");
    }

    [Fact]
    public void Scenario2_RuntimeStrategyChange_UpdatesObserverOutput()
    {
        // Arrange
        var mockTracker = new Mock<ITaskTracker>();
        var mockFactory = new Mock<TrackerFactory>();
        mockFactory.Setup(f => f.CreateTracker()).Returns(mockTracker.Object);

        AnalyticsManager.Instance.SetFactory(mockFactory.Object);
        var context = new TaskContext(new CreateTaskStrategy());
        context.OnTaskProcessed += (action, name) => AnalyticsManager.Instance.NotifyTracking(action, name);

        // Act & Assert (Крок 1: Створення)
        context.ProcessTask("Задача 1");
        mockTracker.Verify(t => t.Track("Створення", "Задача 1"), Times.Once);

        // Act & Assert (Крок 2: Зміна стратегії в рантаймі на Виконання)
        context.SetStrategy(new CompleteTaskStrategy());
        context.ProcessTask("Задача 1");
        mockTracker.Verify(t => t.Track("Виконання", "Задача 1"), Times.Once);
    }

    [Fact]
    public void Scenario3_SingletonStateStability_AcrossMultipleContexts()
    {
        // Arrange
        var mockTracker = new Mock<ITaskTracker>();
        var mockFactory = new Mock<TrackerFactory>();
        mockFactory.Setup(f => f.CreateTracker()).Returns(mockTracker.Object);

        // Встановлюємо фабрику в Singleton ОДИН раз
        AnalyticsManager.Instance.SetFactory(mockFactory.Object);

        // Створюємо два абсолютно різних незалежних контексти завдань
        var context1 = new TaskContext(new CreateTaskStrategy());
        var context2 = new TaskContext(new CompleteTaskStrategy());

        context1.OnTaskProcessed += (action, name) => AnalyticsManager.Instance.NotifyTracking(action, name);
        context2.OnTaskProcessed += (action, name) => AnalyticsManager.Instance.NotifyTracking(action, name);

        // Act
        context1.ProcessTask("Задача А");
        context2.ProcessTask("Задача Б");

        // Assert: Обидва контексти успішно смикнули один і той самий стабільний Singleton
        mockTracker.Verify(t => t.Track("Створення", "Задача А"), Times.Once);
        mockTracker.Verify(t => t.Track("Виконання", "Задача Б"), Times.Once);
    }

    // --- НЕГАТИВНІ / ГРАНИЧНІ СЦЕНАРІЇ ---

    [Fact]
    public void Scenario4_MissingFactoryInSingleton_ThrowsInvalidOperationException()
    {
        // Arrange
        var context = new TaskContext(new CreateTaskStrategy());
        
        // Підписуємо обсервер, але ЗАБУВАЄМО встановити фабрику в Singleton (залишається null)
        context.OnTaskProcessed += (action, name) => AnalyticsManager.Instance.NotifyTracking(action, name);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => context.ProcessTask("Збійна задача"));
        Assert.Equal("Фабрику аналітики не встановлено!", exception.Message);
    }

    [Fact]
    public void Scenario5_EmptyTaskData_AbortsProcessingBeforeObserverNotification()
    {
        // Arrange
        var mockTracker = new Mock<ITaskTracker>();
        var mockFactory = new Mock<TrackerFactory>();
        mockFactory.Setup(f => f.CreateTracker()).Returns(mockTracker.Object);

        AnalyticsManager.Instance.SetFactory(mockFactory.Object);
        var context = new TaskContext(new CreateTaskStrategy());
        context.OnTaskProcessed += (action, name) => AnalyticsManager.Instance.NotifyTracking(action, name);

        // Act & Assert: Передаємо порожній рядок (граничне значення)
        Assert.Throws<ArgumentException>(() => context.ProcessTask("   "));
        
        // Перевіряємо, що через помилку валідації обсервер НЕ викликався і трекер пустий
        mockTracker.Verify(t => t.Track(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}