using System;
using System.Collections.Generic;

namespace IndependentWork22;

// ==========================================
// 1. ПАТЕРН COMPOSITE (Варіант 18: UI Elements)
// ==========================================

/// <summary>
/// Спільний інтерфейс для компонентів графічного інтерфейсу користувача (UI).
/// </summary>
public interface IComponent
{
    void Display();
}

/// <summary>
/// Клас Leaf: Текстова мітка в інтерфейсі.
/// </summary>
public class TextLabel : IComponent
{
    private readonly string _content;

    public TextLabel(string content)
    {
        _content = content ?? throw new ArgumentNullException(nameof(content));
    }

    public void Display()
    {
        Console.Write($"[Текст: \"{_content}\"]");
    }
}

/// <summary>
/// Клас Leaf: Відображення графічного зображення.
/// </summary>
public class ImageDisplay : IComponent
{
    private readonly string _source;

    public ImageDisplay(string source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
    }

    public void Display()
    {
        Console.Write($"[Зображення: {_source}]");
    }
}

/// <summary>
/// Клас Composite: Контейнер, який може містити в собі як окремі елементи, так і інші контейнери.
/// </summary>
public class Container : IComponent
{
    private readonly string _name;
    private readonly List<IComponent> _children = new();

    public Container(string name)
    {
        _name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void Add(IComponent component)
    {
        if (component == null) throw new ArgumentNullException(nameof(component));
        _children.Add(component);
    }

    public void Remove(IComponent component)
    {
        if (component == null) throw new ArgumentNullException(nameof(component));
        _children.Remove(component);
    }

    public void Display()
    {
        Console.Write($"\n Контейнер '{_name}' {{ ");
        for (int i = 0; i < _children.Count; i++)
        {
            _children[i].Display();
            if (i < _children.Count - 1) Console.Write(", ");
        }
        Console.Write(" }");
    }
}

// ==========================================
// 2. ПАТЕРН DECORATOR (Динамічне розширення)
// ==========================================

/// <summary>
/// Абстрактний базовий декоратор, що реалізує той самий контракт, що й об'єкт, який він обгортає.
/// </summary>
public abstract class UIComponentDecorator : IComponent
{
    protected readonly IComponent _component;

    protected UIComponentDecorator(IComponent component)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
    }

    public virtual void Display()
    {
        _component.Display();
    }
}

/// <summary>
/// Конкретний декоратор: Додає до UI-елемента функціональність скролінгу (прокрутки).
/// </summary>
public class ScrollDecorator : UIComponentDecorator
{
    public ScrollDecorator(IComponent component) : base(component) { }

    public override void Display()
    {
        Console.Write(" [Скролінг] -> ");
        base.Display();
    }
}

/// <summary>
/// Конкретний декоратор: Додає до UI-елемента спливаючу текстову підказку (Tooltip).
/// </summary>
public class TooltipDecorator : UIComponentDecorator
{
    private readonly string _tooltipText;

    public TooltipDecorator(IComponent component, string tooltipText) : base(component)
    {
        _tooltipText = tooltipText ?? throw new ArgumentNullException(nameof(tooltipText));
    }

    public override void Display()
    {
        base.Display();
        Console.Write($" (Підказка: \"{_tooltipText}\")");
    }
}

// ==========================================
// 3. ТОЧКА ВХОДУ (Демонстрація ієрархій та обгорток)
// ==========================================

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== UI Конструктор (Composite + Decorator) ===");

        // 1. Створюємо базові поодинокі UI елементи (Leafs)
        IComponent titleLabel = new TextLabel("Головне Вікно Програми");
        IComponent logoImage = new ImageDisplay("logo.png");
        IComponent contentLabel = new TextLabel("Вітаємо у системі PetHaven!");

        // 2. Створюємо деревоподібну структуру (Composite)
        Container mainForm = new Container("Головна Форма");
        Container sidebarPanel = new Container("Бічна Панель");
        Container contentPanel = new Container("Основна Панель");

        // Збираємо ієрархію UI
        sidebarPanel.Add(logoImage);
        sidebarPanel.Add(titleLabel);

        contentPanel.Add(contentLabel);

        mainForm.Add(sidebarPanel);
        mainForm.Add(contentPanel);

        Console.WriteLine("\n--- 1. Відображення чистої ієрархії без декораторів ---");
        mainForm.Display();
        Console.WriteLine("\n");

        // 3. Застосовуємо декоратори динамічно до окремих елементів та цілих груп
        Console.WriteLine("--- 2. Відображення елементів із декораторами в рантаймі ---");

        // Обгортаємо окрему текстову мітку підказкою
        IComponent decoratedLabel = new TooltipDecorator(contentLabel, "Натисніть для оновлення");
        Console.Write("\nДекорований елемент: ");
        decoratedLabel.Display();

        // Обгортаємо всю бічну панель (разом із її вмістом) у скролінг
        IComponent scrolledSidebar = new ScrollDecorator(sidebarPanel);
        Console.Write("\nДекорований підкомпозит: ");
        scrolledSidebar.Display();

        // Обгортаємо головну форму спочатку в скролінг, а потім додаємо глобальну підказку
        IComponent ultraForm = new TooltipDecorator(new ScrollDecorator(mainForm), "Глобальний UI Контекст");
        Console.Write("\n\nГлибоко декорована повна форма застосунку: ");
        ultraForm.Display();

        Console.WriteLine("\n\n=== Демонстрацію патернів успішно завершено ===");
    }
}