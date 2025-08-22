using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;

namespace torosamy_seer2_battle_system.Script.effect.sub;

public abstract class SubAbility(string description) : SubEffect(EffectType.Ability) {
    public readonly string Description = description;
    
    public abstract override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target);
}