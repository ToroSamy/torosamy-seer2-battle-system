namespace torosamy_seer2_battle_system.Script.item;

//TODO
public class CaptureItem(int value, string description) : Item(value, description)
{
    public override string GetDescription() {
        return "恢复精灵" + Value + "点体力";
    }
}