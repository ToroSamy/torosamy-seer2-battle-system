namespace torosamy_seer2_battle_system.Script;

public enum Timing
{
    BeforeAction,       // 施放前
    OnAction,           // 施放时（意图生成完成，准备提交）
    AfterAction,        // 施放后
    TurnStart,          // 回合开始
    TurnEnd,            // 回合结束
    OnDamageDealt,      // 造成伤害后
    OnDamageTaken,      // 承受伤害后
    OnApplyMark,        // 施加印记时
    OnRemoveMark,       // 移除印记时
    OnFaint             // 倒下时
}