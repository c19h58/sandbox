using Godot;

namespace SandBox.Modules.Elements;

/// <summary>
/// Static description of an element. Behaviour lives in the simulation,
/// this class only stores data needed by the registry, UI and renderer.
/// </summary>
public sealed class ElementDefinition
{
    public ElementType Type { get; }
    public string Name { get; }
    public string Description { get; }
    public Color Color { get; }
    public string IconPath { get; }
    public bool IsIndestructible { get; }
    public bool IsFlammable { get; }
    public ElementType BurnResult { get; }
    public int BrushRadius { get; }
    public bool IsPlaceholder { get; }

    public ElementDefinition(
        ElementType type,
        string name,
        string description,
        Color color,
        string iconPath,
        bool isIndestructible,
        bool isFlammable,
        ElementType burnResult,
        int brushRadius,
        bool isPlaceholder = false)
    {
        Type = type;
        Name = name;
        Description = description;
        Color = color;
        IconPath = iconPath;
        IsIndestructible = isIndestructible;
        IsFlammable = isFlammable;
        BurnResult = burnResult;
        BrushRadius = brushRadius;
        IsPlaceholder = isPlaceholder;
    }
}
