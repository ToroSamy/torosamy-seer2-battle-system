using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect.sub.status;

public abstract class SubStatus(string name, string description, StatusCondition status, int duration) : SubEffect(EffectType.Status) {
    public readonly string Name = name;

    public readonly string Description = description;

    public readonly StatusCondition Status = status;

    public int Duration = duration;
    
    public abstract override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target);
}

public enum StatusCondition {
    Burn,
    Frostbite
}