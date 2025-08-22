using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.mark;
using torosamy_seer2_battle_system.Script.effect.sub.skills;

namespace torosamy_seer2_battle_system.Script.sub.laaoye.mark;



public sealed class ZhongZiNengLiangMark(int count, int duration) : SubMark(
    2, 
    count, 
    duration, 
    "种子能量", 
    "使自己受到的伤害减少20%"){

    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData owner, SinglePlayerBattleData target) {
        if (Duration > 0) Duration--;

        owner.ActiveSprite.CurrentDefenseK.Add(0.8);
        
        publicBattleData.Logs.Add(Name + " 效果发动了");
    }
}