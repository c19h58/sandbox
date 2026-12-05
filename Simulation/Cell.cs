using SandBox.Modules.Elements;

namespace SandBox.Simulation;

public struct Cell
{
    public ElementType Type;
    public float Life;
    public bool LeavesCoal;
    public bool Falls;
    public float CoalHeat;
    public float ReactionProgress;

    public bool IsHot => Type == ElementType.Coal && CoalHeat > 0;

    public Cell(ElementType type, float life = 0f, bool leavesCoal = false)
    {
        Type = type;
        Life = life;
        LeavesCoal = leavesCoal;
        Falls = false;
        CoalHeat = 0f;
        ReactionProgress = 0f;
    }

    public static Cell Empty => new(ElementType.Empty);
}
