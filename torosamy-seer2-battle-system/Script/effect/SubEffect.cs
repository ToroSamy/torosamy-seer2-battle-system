using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect;

public abstract class SubEffect(EffectType effectType) {
    public readonly EffectType EffectType = effectType;
    
    public abstract void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target);
}


public enum EffectType {
    Mark,
    Stat,
    Status,
    Weather,
    Skill,
    Ability,
    Badge,
    Damage
}