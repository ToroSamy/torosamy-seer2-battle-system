namespace torosamy_seer2_battle_system.Script.item;

public abstract class Item(int value, string label)  {
    public readonly int Value = value;
    public readonly string Label = label;

    public abstract string GetDescription();
}