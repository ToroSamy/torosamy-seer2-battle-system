using System;
using System.Collections.Generic;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.effect.sub.skills.sub;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.sub.feiyite.skills;

namespace torosamy_seer2_battle_system.Script.sub.feiyite;

public sealed class FeiYiTe : OriginalSprite {
    private FeiYiTe() : base(
        numbersID: 44,
        id: 97, 
        name: "飞伊特", 
        description: "飞伊特和所有飞行系的精灵一样，向往自由，来去如风。", 
        spriteType: SpriteType.Flying,
        speciesStrength: new Dictionary<SpriteStatistic, int> {
            { SpriteStatistic.Speed, 164 },
            { SpriteStatistic.Attack, 169 },
            { SpriteStatistic.Defense, 162 },
            { SpriteStatistic.SpecialAttack, 182 },
            { SpriteStatistic.SpecialDefense, 162 },
            { SpriteStatistic.Health, 179 } 
        },
        ability: FeiXuanZhiGuang.Instance, 
        badge: FeiXuanBadge.Instance, 
        skills: new List<SubSkill> {
            ChongZhuang.Instance,
            ZhongJi.Instance,
            YiTeLingYu.Instance,
            FeiXuanZhiYu.Instance
        }
     ) {
        OriginalSprites[Id] = this;
    }
    public static readonly FeiYiTe Instance = new ();
}