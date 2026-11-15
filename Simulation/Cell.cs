using SandBox.Modules.Elements;

namespace SandBox.Simulation;

/// <summary>
/// One cell of the world grid. Life is used by fire; LeavesCoal marks
/// wood that was ignited and should leave coal behind.
/// </summary>
public struct Cell
{
    public ElementType Type;
    public float Life;
    public bool LeavesCoal;

    public Cell(ElementType type, float life = 0f, bool leavesCoal = false)
    {
        Type = type;
        Life = life;
        LeavesCoal = leavesCoal;
    }

    public static Cell Empty => new(ElementType.Empty);
}
