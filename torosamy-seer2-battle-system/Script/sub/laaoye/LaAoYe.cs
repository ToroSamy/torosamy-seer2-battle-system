using System.Collections.Generic;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.effect.sub.skills.sub;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.sub.feiyite;
using torosamy_seer2_battle_system.Script.sub.feiyite.skills;
using torosamy_seer2_battle_system.Script.sub.laaoye.skill;

namespace torosamy_seer2_battle_system.Script.sub.laaoye;


public sealed class LaAoYe : OriginalSprite {
    private LaAoYe() : base(
        numbersID: 3,
        id: 9, 
        name: "拉奥叶", 
        description: "对自己关心很少 有时只顾着帮助别的精灵忘记自己受了重伤。", 
        spriteType: SpriteType.Grass,
        speciesStrength: new Dictionary<SpriteStatistic, int> {
            { SpriteStatistic.Speed, 145 },
            { SpriteStatistic.Attack, 154 },
            { SpriteStatistic.Defense, 183 },
            { SpriteStatistic.SpecialAttack, 163 },
            { SpriteStatistic.SpecialDefense, 188 },
            { SpriteStatistic.Health, 191 }
        },
        ability: LaAoYeAbility.Instance, 
        badge: LaAoYeBadge.Instance, 
        skills: [
            ChongZhuang.Instance,
            ZhongJi.Instance,
            ZhiYu.Instance,
            ZhongZiNengLiang.Instance
        ]
    ) {
        OriginalSprites[Id] = this;
    }

    public static readonly LaAoYe Instance = new ();
}