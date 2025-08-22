namespace torosamy_seer2_battle_system.Script.item;
using System.Collections.Generic;
public sealed class AngerItem(AngerItem.Type itemType, int value, string label)
    : Item(value, label) {
    public enum Type {
        Junior, Intermediate, Advanced, Special, Super
    }
    public Type ItemType = itemType;
    
    public static readonly AngerItem Junior = new(Type.Junior, 10, "初级怒气药剂");
    public static readonly AngerItem Intermediate = new(Type.Intermediate, 20, "中级怒气药剂");
    public static readonly AngerItem Advanced = new(Type.Advanced, 30, "高级怒气药剂");
    public static readonly AngerItem Special = new(Type.Special, 40, "特级怒气药剂");
    public static readonly AngerItem Super = new(Type.Super, 50, "超级怒气药剂");
    
    private static readonly Dictionary<Type, AngerItem> AngerItems = new() {
        { Type.Junior, Junior },
        { Type.Intermediate, Intermediate },
        { Type.Advanced, Advanced },
        { Type.Special, Special },
        { Type.Super, Super }
    };

    public override string GetDescription() {
        return "恢复" + Value + "点怒气";
    }
}