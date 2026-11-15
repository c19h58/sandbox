using Godot;
using SandBox.Modules;

namespace SandBox.Modules.Elements;

/// <summary>
/// The first element set: wall, wood, fire and the coal placeholder.
/// </summary>
public static class ElementCatalog
{
    public static ModuleRegistry CreateRegistry()
    {
        var registry = new ModuleRegistry();

        registry.Register(new ElementDefinition(
            ElementType.Wall,
            "Wall",
            "Indestructible block. No element can damage it.",
            new Color(0.55f, 0.57f, 0.61f),
            "res://Assets/Icons/element_wall.svg",
            isIndestructible: true,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 3));

        registry.Register(new ElementDefinition(
            ElementType.Wood,
            "Wood",
            "Burns on contact with fire and turns into coal.",
            new Color(0.58f, 0.36f, 0.18f),
            "res://Assets/Icons/element_wood.svg",
            isIndestructible: false,
            isFlammable: true,
            burnResult: ElementType.Coal,
            brushRadius: 3));

        registry.Register(new ElementDefinition(
            ElementType.Fire,
            "Fire",
            "Ignites flammable elements and burns out on its own.",
            new Color(1f, 0.55f, 0.12f),
            "res://Assets/Icons/element_fire.svg",
            isIndestructible: false,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 1));

        registry.Register(new ElementDefinition(
            ElementType.Coal,
            "Coal (placeholder)",
            "Inert placeholder left after wood burns.",
            new Color(0.25f, 0.25f, 0.28f),
            "res://Assets/Icons/element_coal.svg",
            isIndestructible: false,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 2,
            isPlaceholder: true));

        return registry;
    }
}
