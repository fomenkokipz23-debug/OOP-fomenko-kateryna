using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace IndependentWork24;

// =========================================================================
// 1. ІНТЕГРОВАНА СИСТЕМА ПАТЕРНІВ (Composite + Decorator для UI)
// =========================================================================

public interface IUiComponent
{
    string Render(); // Повертає рядок для перевірки в Assert-ах
}

// Leaf 1: Текст
public class TextLabel : IUiComponent
{
    private readonly string _text;
    public TextLabel(string text) => _text = text ?? throw new ArgumentNullException(nameof(text));
    public string Render() => $"[Text: {_text}]";
}

// Leaf 2: Зображення
public class ImageDisplay : IUiComponent
{
    private readonly string _src;
    public ImageDisplay(string src) => _src = src ?? throw new ArgumentNullException(nameof(src));
    public string Render() => $"[Img: {_src}]";
}

// Composite: Контейнер-група
public class UiContainer : IUiComponent
{
    private readonly string _name;
    private readonly List<IUiComponent> _children = new();

    public UiContainer(string name) => _name = name ?? throw new ArgumentNullException(nameof(name));

    public void Add(IUiComponent component)
    {
        if (component == null) throw new ArgumentNullException(nameof(component));
        _children.Add(component);
    }

    public int ChildCount => _children.Count;

    public string Render()
    {
        var sb = new StringBuilder();
        sb.Append($"<{_name}>");
        for (int i = 0; i < _children.Count; i++)
        {
            sb.Append(_children[i].Render());
            if (i < _children.Count - 1) sb.Append(",");
        }
        sb.Append($"</{_name}>");
        return sb.ToString();
    }
}

// Base Decorator
public abstract class UiDecorator : IUiComponent
{
    protected readonly IUiComponent _component;
    protected UiDecorator(IUiComponent component) => _component = component ?? throw new ArgumentNullException(nameof(component));
    public virtual string Render() => _component.Render();
}

// Concrete Decorator 1: Border (Рамка)
public class BorderDecorator : UiDecorator
{
    public BorderDecorator(IUiComponent component) : base(component) { }
    public override string Render() => $"Border({base.Render()})";
}

// Concrete Decorator 2: Scroll (Прокрутка)
public class ScrollDecorator : UiDecorator
{
    public ScrollDecorator(IUiComponent component) : base(component) { }
    public override string Render() => $"Scroll({base.Render()})";
}

// =========================================================================
// 2. НАБІР ІНТЕГРАЦІЙНИХ ТЕСТІВ (3 Позитивні + 1 Негативний/Граничний)
// =========================================================================

public class UiPatternsIntegrationTests
{
    [Fact]
    public void Test1_BaseCompositeRendering_ReturnsCorrectTreeStructure()
    {
        // Arrange (Будуємо чисте дерево Composite без декораторів)
        var rootContainer = new UiContainer("Panel");
        rootContainer.Add(new TextLabel("Hello"));
        rootContainer.Add(new ImageDisplay("avatar.png"));

        // Act
        string result = rootContainer.Render();

        // Assert
        Assert.Equal("<Panel>[Text: Hello],[Img: avatar.png]</Panel>", result);
    }

    [Fact]
    public void Test2_SingleDecoratorOnLeaf_AddsCorrectFormatting()
    {
        // Arrange
        IUiComponent text = new TextLabel("Welcome");
        IUiComponent decoratedText = new BorderDecorator(text);

        // Act
        string result = decoratedText.Render();

        // Assert
        Assert.Equal("Border([Text: Welcome])", result);
    }

    [Fact]
    public void Test3_DeepNestedDecoratorsOnFullCompositeTree()
    {
        // Arrange: Будуємо дерево
        var form = new UiContainer("Form");
        form.Add(new TextLabel("Username"));
        
        // Обгортаємо весь Композит спочатку в Рамку, а потім у Скролінг
        IUiComponent decoratedForm = new ScrollDecorator(new BorderDecorator(form));

        // Act
        string result = decoratedForm.Render();

        // Assert: Перевіряємо рекурсивне накладання шарів
        Assert.Equal("Scroll(Border(<Form>[Text: Username]</Form>))", result);
    }

    [Fact]
    public void Test4_Negative_AddNullToComposite_ThrowsArgumentNullException()
    {
        // Arrange
        var container = new UiContainer("MainPanel");

        // Act & Assert (Граничний кейс: захист системи від передачі null-компонентів)
        Assert.Throws<ArgumentNullException>(() => container.Add(null!));
        Assert.Equal(0, container.ChildCount);
    }
}