using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;

namespace torosamy_seer2_battle_system.Script.sub.feiyite;

public sealed class FeiXuanZhiGuang : SubAbility {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        if (user.SpeedFaster) {
            user.AddAnger(5);
            publicBattleData.Logs.Add("飞伊特的特性发动了");
        }
        
    }
    
    private FeiXuanZhiGuang() : base("先出手时 怒气增加5点") {}
    
    public static readonly FeiXuanZhiGuang Instance = new ();
}