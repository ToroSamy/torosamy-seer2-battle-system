using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.sub.feiyite.skills;
using torosamy_seer2_battle_system.Script.sub.laaoye.mark;

namespace torosamy_seer2_battle_system.Script.sub.laaoye.skill;


public sealed class ZhongZiNengLiang : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(10);
        
        
        var mark = new ZhongZiNengLiangMark(4, -1);

        user.ActiveSprite.BattleMarks[mark.Id] = mark;

        
        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name);
    }
    
    
    private ZhongZiNengLiang() : base(
        0,
        10, 
        60, 
        -1, //-1 则必中
        SkillType.Special, 
        SpriteType.Grass, 
        "种子能量", 
        "无视Miss使自身获得4个种子能量") {
    }
        
    public static readonly ZhongZiNengLiang Instance = new ();
}