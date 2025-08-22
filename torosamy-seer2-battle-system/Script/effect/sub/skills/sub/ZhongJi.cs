using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.effect.sub.skills.sub;



public sealed class ZhongJi : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(5);
        
        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name);
    }
    
    private ZhongJi() : base(
        0,
        5,
        60,
        100,
        SkillType.Physical,
        SpriteType.Normal,
        "重击", "比冲锋梗强力的技能") {
    }
        
    public static readonly ZhongJi Instance = new ();
}