using UnityEditor;
using UnityEngine;


public class waterPurifier : Building
{
    public float CraftTime = 2f;

    readonly Inventory stotage = new Inventory();

    public int MaxSlots = 9;
    public BuildingDef Def { get; private set; }
    public Vector2Int Cell { get; private set; }
    public Direction Facing { get; private set; }

    public const int Oreder = 15;

    public override bool TryInsert(ItemType item)
    {
        if (stotage.Total >= MaxSlots)
        {
            return false;
        }
        stotage.Add(item);
        return true;
    }
    public override void Init(BuildingDef def, Vector2Int cell, Direction facing)
    {
        Def = def;
        Cell = cell;
        transform.position = WorldGrid.CellCenter(cell);

        BuildingVisuals.Create(transform, def, Oreder);
        SetFacing(facing);
        OnBuilt();
    }

    public static ItemType GetItemCraft(ItemType t) // 
    {
        switch (t)
        {
            case ItemType.IronOre: return ItemType.IronPlate;
            case ItemType.CopperOre: return ItemType.CopperPlate;
            case ItemType.Stone: return ItemType.StoneBrick;
            default: return ItemType.None;
        }
    }
}