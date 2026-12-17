using UnityEditor;
using UnityEngine;


public class waterPurifier : Building
{
    public float CraftTime = 2f;

    readonly Inventory stotage = new Inventory();

    public int MaxSlots = 9;


    public const int Oreder = 15;


    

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
    { // ToDo Хардкод менять както)
        Building WaterPumpConnectionTaget = World.GetBuilding(new Vector2Int(OutputCell.x - 1, OutputCell.y - 1));
        Building TankerConnectiontarget = World.GetBuilding(new Vector2Int(OutputCell.x + 1, OutputCell.y - 1));
        if ((WaterPumpConnectionTaget != null &&
            TankerConnectiontarget != null) &&
            WaterPumpConnectionTaget.Def.Type == BuildingType.WaterPump &&
            TankerConnectiontarget.Def.Type == BuildingType.WaterTank)
        {
            IsConnected = true;
        }
        else { IsConnected = false; }
        return IsConnected;
    }


    public void Update()
    {
        GetConnection();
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

    public override string GetInfo()
    {
        return "Подключение:" + IsConnected;
    }
}