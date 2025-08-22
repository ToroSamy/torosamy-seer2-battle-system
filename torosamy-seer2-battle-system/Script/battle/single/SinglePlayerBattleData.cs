using System;
using System.Collections.Generic;
using torosamy_seer2_battle_system.Script.effect;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.player;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.utils;

namespace torosamy_seer2_battle_system.Script.battle.single;

public sealed class SinglePlayerBattleData {
    private int Anger;

    public List<SpriteBattleData> SpriteBattleDatas = new();

    public SpriteBattleData ActiveSprite;

    public bool SpeedFaster;

    public bool IsLoseBattle() {
        foreach (var battleData in SpriteBattleDatas) {
            if (battleData.GetCurrentHealth() > 0) {
                return false;
            }
        }

        return true;
    }

    public int GetAnger() {
        return Anger;
    }
    
    public void ReduceAnger(int anger) {
        if (Anger - anger <= 0) {
            Anger = 0;
            return;
        }

        Anger -= anger;
    }
    
    public void AddAnger(int anger) {
        if (Anger + anger > 100) {
            Anger = 100;
            return;
        }

        Anger += anger;
    }
    
    public SinglePlayerBattleData(Player player) {
        Anger = 20;
        
        var playerSprites = player.Sprites;

        foreach (var bagData in playerSprites) {
            SpriteBattleDatas.Add(new SpriteBattleData(bagData));
        }
        
        foreach (SpriteBattleData battleData in SpriteBattleDatas) {
            if (battleData.GetCurrentHealth() > 0) {
                ActiveSprite = battleData;
                break;
            }
        }
    }

    public void Execute(SubSkill battleSkill, PublicBattleData publicBattleData, SinglePlayerBattleData target) {
        foreach (EffectExecutor executor in ActiveSprite.EffectExecutors) {
            executor.Effect.Execute(battleSkill, publicBattleData, this, target);
        }
        
        ActiveSprite.EffectExecutors.Clear();
    }

    public bool IsHit(SubSkill battleSkill, PublicBattleData publicBattleData, SinglePlayerBattleData target) {
        if (battleSkill.HitRate < 0) {
            return true;
        }
        
        double targetDogeRate = 0.0625;
        foreach (var k in target.ActiveSprite.CurrentDogeRateK) {
            targetDogeRate *= k;
        }
        target.ActiveSprite.CurrentDogeRateK.Clear();

        double userHitRate = 1.0;
        foreach (var k in ActiveSprite.CurrentHitRateK) {
            userHitRate *= k;
        }
        ActiveSprite.CurrentHitRateK.Clear();

        
        if (GlobalUtils.GenerateRandomDecimal() > userHitRate - targetDogeRate) {
            publicBattleData.Logs.Add(target.ActiveSprite.OriginalSprite.Name + " 闪避了 " + battleSkill.Name);
            return false;
        }

        return true;
    }

    public void Damage(SubSkill battleSkill, PublicBattleData publicBattleData, SinglePlayerBattleData target) {
        if (battleSkill.SkillType == SkillType.Change) {
            return;
        }
        
        
        double damageBaseRate = battleSkill.SkillType == SkillType.Physical
            ? ActiveSprite.BaseAttack / target.ActiveSprite.BaseDefense
            : ActiveSprite.BaseSpecialAttack / target.ActiveSprite.BaseSpecialDefense;

        double damageBaseValue = (2 * ActiveSprite.Level + 10) / 255 * damageBaseRate * battleSkill.Power + 2;
        
        //计算增伤
        foreach (var k in ActiveSprite.CurrentDamageK) {
            damageBaseValue *= k;
        }
        ActiveSprite.CurrentDamageK.Clear();
        
        //计算减伤
        foreach (var k in target.ActiveSprite.CurrentDefenseK) {
            damageBaseValue *= k;
        }
        target.ActiveSprite.CurrentDefenseK.Clear();
        double criticalRate = 0.5;
        foreach (var k in ActiveSprite.CurrentCriticalRateK) {
            criticalRate *= k;
        }
        ActiveSprite.CurrentCriticalRateK.Clear();
        //暴击计算
        damageBaseRate *= GlobalUtils.GenerateRandomDecimal() < criticalRate ? 2.0 : 1.0;
        
        //本系加成
        damageBaseRate *= battleSkill.SpriteType == ActiveSprite.OriginalSprite.SpriteType ? 1.5 : 1.0;
        
        //属性克制加成
        if (ActiveSprite.OriginalSprite.SpriteType.attackEffects.ContainsKey(target.ActiveSprite.OriginalSprite.SpriteType.type)) {
            damageBaseValue *=
                ActiveSprite.OriginalSprite.SpriteType.attackEffects
                    [target.ActiveSprite.OriginalSprite.SpriteType.type];
        }

        var value = (int)damageBaseValue;
        publicBattleData.Logs.Add(ActiveSprite.OriginalSprite.Name + " 对 " + target.ActiveSprite.OriginalSprite.Name + " 造成了 " + value + " 点伤害!");
        

        target.ActiveSprite.ReduceCurrentHealth(value);
    }

    public void ApplySkillAfterUse() {
        //异常状态效果添加
        foreach (var status in ActiveSprite.BattleStatus) {
            if (status.Value.Duration != 0) {
                ActiveSprite.EffectExecutors.Add(new EffectExecutor(status.Value, Timing.AfterAction, EffectSource.Status, 100));
                continue;
            }
            
            if (status.Value.Duration == 0) {
                ActiveSprite.BattleStatus.Remove(status.Key);
            }
            
        }
    }
    
    
    public void ApplySkillOnUse(SubSkill battleSkill, PublicBattleData publicBattleData) {
        //技能本体效果添加
        ActiveSprite.EffectExecutors.Add(new EffectExecutor(
            battleSkill, Timing.OnAction, EffectSource.Skill, 100
        ));
        
        //天气效果添加
        ActiveSprite.EffectExecutors.Add(new EffectExecutor(
            publicBattleData.Weather, Timing.AfterAction, EffectSource.Weather, 100
        ));

    }
    
    public void ApplySkillBeforeUse() {
        //特性效果添加
        ActiveSprite.EffectExecutors.Add(new EffectExecutor(
            ActiveSprite.OriginalSprite.SpriteAbility, Timing.TurnStart, EffectSource.Ability, 100
        ));
        
        //如果有纹章 添加纹章效果
        if (ActiveSprite.Badged) {
            ActiveSprite.EffectExecutors.Add(new EffectExecutor(
                ActiveSprite.OriginalSprite.SpriteBadge, Timing.TurnStart, EffectSource.Badge, 100
            ));
        }
        
        //印记效果添加
        foreach (var mark in ActiveSprite.BattleMarks) {
            if (mark.Value.Duration != 0) {//-1永久 0以上 还有效果
                ActiveSprite.EffectExecutors.Add(new EffectExecutor(mark.Value, Timing.AfterAction, EffectSource.Mark, 100));
                continue;
            }

            if (mark.Value.Duration == 0) {//
                ActiveSprite.BattleMarks.Remove(mark.Key);
            }
        }
    }
}