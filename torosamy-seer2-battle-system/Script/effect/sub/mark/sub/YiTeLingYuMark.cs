using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;

namespace torosamy_seer2_battle_system.Script.effect.sub.mark.sub;

public sealed class YiTeLingYuMark(int count, int duration) : SubMark(
    1, 
    count, 
    duration, 
    "伊特领域", 
    "使自己增加5%致命率, 使对手降低5%致命率"){

    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData owner, SinglePlayerBattleData target) {
        if (Duration > 0) Duration--;

        owner.ActiveSprite.CurrentCriticalRateK.Add(1.05);
        target.ActiveSprite.CurrentCriticalRateK.Add(0.95);
        
        publicBattleData.Logs.Add(Name + " 效果发动了");
    }
}