using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.effect.sub.skills.sub;

public sealed class ChongZhuang : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(0);
        
        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name);
    }
    
    private ChongZhuang() : base(
        0,
        0,
        35,
        100,
        SkillType.Physical, 
        SpriteType.Normal , 
        "冲撞", "向对手冲撞过去") {
    }
        
    public static readonly ChongZhuang Instance = new ();
}