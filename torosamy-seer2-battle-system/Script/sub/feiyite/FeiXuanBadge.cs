using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;

namespace torosamy_seer2_battle_system.Script.sub.feiyite;

public sealed class FeiXuanBadge : SubBadge{
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        if (user.SpeedFaster) {
            user.AddAnger(5);
            publicBattleData.Logs.Add("飞伊特的纹章发动了");
        }
        
        
        
    }
        
    private FeiXuanBadge() : base("使特性增加的怒气额外增加5点") {}
    
    public static readonly FeiXuanBadge Instance = new ();
}