using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sub.feiyite;

namespace torosamy_seer2_battle_system.Script.sub.laaoye;


public sealed class LaAoYeBadge : SubBadge{
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        //治愈技能中检测徽章是否存在实现
        return;
    }
        
    private LaAoYeBadge() : base("使恢复体力的技能有20%几率造成2倍的恢复量") {}
    
    public static readonly LaAoYeBadge Instance = new ();
}