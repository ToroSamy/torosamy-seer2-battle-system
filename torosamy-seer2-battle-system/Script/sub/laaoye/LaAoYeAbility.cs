using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sub.feiyite;

namespace torosamy_seer2_battle_system.Script.sub.laaoye;


public sealed class LaAoYeAbility : SubAbility {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        if (user.ActiveSprite.GetCurrentHealth() < user.ActiveSprite.MaxHealth * 0.25) {
            user.ActiveSprite.CurrentDefenseK.Add(0.75);
            publicBattleData.Logs.Add("拉奥叶的特性发动了");
        }
    }
    
    private LaAoYeAbility() : base("体力不足1/4时受到伤害减少25%") {}
    
    public static readonly LaAoYeAbility Instance = new ();
}