using Godot;
using SandBox.Modules;

namespace SandBox.Modules.Elements;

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
            "Coal",
            "Fire heats coal for 15 seconds. Water boils after two seconds of contact with hot coal.",
            new Color(0.25f, 0.25f, 0.28f),
            "res://Assets/Icons/element_coal.svg",
            isIndestructible: false,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 2));

        registry.Register(new ElementDefinition(
            ElementType.Water,
            "Water",
            "Flows down and puts out burning wood and fire.",
            new Color("#0492AF"),
            "res://Assets/Icons/element_water.svg",
            isIndestructible: false,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 3));

        registry.Register(new ElementDefinition(
            ElementType.Oil,
            "Oil",
            "Floats on water and ignites on contact with fire.",
            new Color("#808000"),
            "res://Assets/Icons/element_oil.svg",
            isIndestructible: false,
            isFlammable: true,
            burnResult: ElementType.Empty,
            brushRadius: 3));

        registry.Register(new ElementDefinition(
            ElementType.Ice,
            "Ice",
            "Melts into water in 20 seconds, or in 4 seconds next to fire or hot coal.",
            new Color("#2C8CCC"),
            "res://Assets/Icons/element_ice.svg",
            isIndestructible: false,
            isFlammable: false,
            burnResult: ElementType.Empty,
            brushRadius: 3));

        return registry;
    }
}
