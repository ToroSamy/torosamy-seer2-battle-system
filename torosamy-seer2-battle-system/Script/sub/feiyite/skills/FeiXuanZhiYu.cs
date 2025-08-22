using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.mark.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.sub.feiyite.skills;


public sealed class FeiXuanZhiYu : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(10);

        target.ReduceAnger(5);

        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name);
    }
    
    
    private FeiXuanZhiYu() : base(
        0,
        10, 
        70, 
        100,
        SkillType.Special, 
        SpriteType.Flying, 
        "飞旋之羽", 
        "放出旋转的飞羽 使对手怒气减少5点") {
    }
        
    public static readonly FeiXuanZhiYu Instance = new ();
}