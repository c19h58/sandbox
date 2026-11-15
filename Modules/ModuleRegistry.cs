using System;
using System.Collections.Generic;
using SandBox.Modules.Elements;

namespace SandBox.Modules;

/// <summary>
/// Registry of game elements. New elements can be added by registering
/// another definition without changing the simulation core.
/// </summary>
public sealed class ModuleRegistry
{
    private readonly Dictionary<ElementType, ElementDefinition> _byType = new();
    private readonly List<ElementDefinition> _elements = new();

    public IReadOnlyList<ElementDefinition> Elements => _elements;

    public void Register(ElementDefinition definition)
    {
        if (!_byType.TryAdd(definition.Type, definition))
        {
            throw new InvalidOperationException($"Element '{definition.Type}' is already registered.");
        }

        _elements.Add(definition);
    }

    public ElementDefinition Get(ElementType type)
    {
        return _byType.TryGetValue(type, out var definition)
            ? definition
            : throw new KeyNotFoundException($"Element '{type}' is not registered.");
    }

    public bool TryGet(ElementType type, out ElementDefinition definition)
    {
        if (_byType.TryGetValue(type, out var found))
        {
            definition = found;
            return true;
        }

        definition = null!;
        return false;
    }
}
