using UnityEditor;
using UnityEngine;


public class waterPurifier : Building
{
    public float CraftTime = 2f;

    readonly Inventory stotage = new Inventory();

    public int MaxSlots = 9;


    public const int Oreder = 15;


    public Building WaterPumpConnectionTaget;
    public bool IsConnected = false;

    public override bool TryInsert(ItemType item)
    {
        if (stotage.Total >= MaxSlots)
        {
            return false;
        }
        stotage.Add(item);
        return true;
    }

    public bool GetConnection()
    {
        Building target = World.GetBuilding(OutputCell);

        WaterPumpConnectionTaget = World.GetBuilding(new Vector2Int(OutputCell.x - 1, OutputCell.y - 1));
        var test = this;
        return target != null;
    }


    public void Update()
    {
        GetConnection();////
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