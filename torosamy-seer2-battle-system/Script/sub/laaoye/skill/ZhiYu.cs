using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.sub.feiyite.skills;
using torosamy_seer2_battle_system.Script.utils;

namespace torosamy_seer2_battle_system.Script.sub.laaoye.skill;


public sealed class ZhiYu : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(20);

        var id = user.ActiveSprite.OriginalSprite.Id;

        bool isLaAo = id is 7 or 8 or 9;

        var k = user.ActiveSprite.Badged && GlobalUtils.GenerateRandomDecimal() < 0.3 && isLaAo ? 2.0 : 1.0;

        var value = (int)(user.ActiveSprite.MaxHealth * 0.25 * k);
        user.ActiveSprite.AddCurrentHealth(value);
        

        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name + ", 恢复了 "+ value + " 点血量");
    }
    
    
    private ZhiYu() : base(
        0,
        20, 
        0, 
        100,
        SkillType.Change, 
        SpriteType.Grass, 
        "治愈", 
        "用叶子滋润回复自己体力") {
    }
        
    public static readonly ZhiYu Instance = new ();
}