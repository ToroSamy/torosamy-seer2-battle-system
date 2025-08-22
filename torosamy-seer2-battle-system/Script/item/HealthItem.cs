namespace torosamy_seer2_battle_system.Script.item;
using System.Collections.Generic;
public sealed class HealthItem(HealthItem.Type itemType, int value, string label)
    : Item(value, label) {
    public enum Type {
        Junior, Intermediate, Advanced, Special, Super, Efficient, Banlangen, Smelt
    }
    public readonly  Type ItemType = itemType;
    
    
    public override string GetDescription() {
        return "恢复精灵" + Value + "点体力";
    }

    public static readonly HealthItem Junior = new(Type.Junior, 20, "初级体力药剂");
    public static readonly HealthItem Intermediate = new(Type.Intermediate, 50, "中级体力药剂");
    public static readonly HealthItem Advanced = new(Type.Advanced, 100, "高级体力药剂");
    public static readonly HealthItem Banlangen = new(Type.Banlangen, 150, "板蓝根冲剂");
    public static readonly HealthItem Special = new(Type.Special, 200, "特级体力药剂");
    public static readonly HealthItem Smelt = new(Type.Smelt, 250, "熔炼体力药剂");
    public static readonly HealthItem Super = new(Type.Super, 300, "超级体力药剂");
    public static readonly HealthItem Efficient = new(Type.Efficient, 350, "高效体力药剂");
    
    private static readonly Dictionary<Type, HealthItem> HealthItems = new() {
        { Type.Junior, Junior },
        { Type.Intermediate, Intermediate },
        { Type.Advanced, Advanced },
        { Type.Banlangen, Banlangen },
        { Type.Special, Special },
        { Type.Smelt, Smelt },
        { Type.Super, Super },
        { Type.Efficient, Efficient }
    };
}