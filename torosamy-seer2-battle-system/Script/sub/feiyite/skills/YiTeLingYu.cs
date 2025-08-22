using System;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.mark.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.sub.feiyite.skills;

public sealed class YiTeLingYu : SubSkill {
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        user.ReduceAnger(10);
        YiTeLingYuMark yiTeLingYu = new YiTeLingYuMark(1, -1);
        
        // if 
        user.ActiveSprite.BattleMarks[yiTeLingYu.Id] =  yiTeLingYu;
        target.ActiveSprite.BattleMarks[yiTeLingYu.Id] =  yiTeLingYu;

        publicBattleData.Logs.Add(user.ActiveSprite.OriginalSprite.Name + " 使用了 " + Name);
    }
    
    
    private YiTeLingYu() : base(
        0,
        10, 
        0, 
        100,
        SkillType.Change, 
        SpriteType.Normal, 
        "伊特领域", "施展伊特领域 使双方都附加伊特领域") {
    }
        
    public static readonly YiTeLingYu Instance = new ();
}