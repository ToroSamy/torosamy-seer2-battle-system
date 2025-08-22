using System;
using System.Collections.Generic;
using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.effect;
using torosamy_seer2_battle_system.Script.effect.sub.mark;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.effect.sub.status;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.sprite;

public class SpriteBattleData(SpriteBagData spriteBagData) {
    public readonly OriginalSprite OriginalSprite = spriteBagData.OriginalSprite;

    public readonly bool Badged = spriteBagData.SpriteBaseData.Badged;

    public readonly List<SubSkill> BattleSkills = spriteBagData.BattleSkills;

    public readonly double Level = spriteBagData.SpriteBaseData.GetLevel();
    
    //-6 ~ 6
    public readonly Dictionary<SpriteStatistic, int> StatChanges = new() {
        { SpriteStatistic.Attack, 0 },
        { SpriteStatistic.Defense, 0 },
        { SpriteStatistic.Health, 0 },
        { SpriteStatistic.Speed, 0 },
        { SpriteStatistic.SpecialAttack, 0 },
        { SpriteStatistic.SpecialDefense, 0 }
    };
    
    public Dictionary<int, SubMark> BattleMarks { get; } = new();
    
    public Dictionary<StatusCondition, SubStatus> BattleStatus { get; } = new();
    
    
    
    public List<EffectExecutor> EffectExecutors = new();
    
    private int CurrentHealth = (int)spriteBagData.GetStatistic(SpriteStatistic.Health);

    public double GetCurrentHealth() {
        return CurrentHealth;
    }
    
    public void ReduceCurrentHealth(int heath) {
        if (CurrentHealth < heath) {
            CurrentHealth = 0;
            return;
        }
        CurrentHealth -= heath;
    }
    
    public void AddCurrentHealth(int heath) {
        if (CurrentHealth + heath > MaxHealth) {
            CurrentHealth = MaxHealth;
            return;
        }

        CurrentHealth += heath;
    }
    
    public List<double> CurrentCriticalRateK = [];
    
    public List<double> CurrentHitRateK = [];
    
    public List<double> CurrentDogeRateK = [];

    public List<double> CurrentDamageK = [];
    
    public List<double> CurrentDefenseK = [];
    
    public readonly int MaxHealth = (int)spriteBagData.GetStatistic(SpriteStatistic.Health);
    
    public readonly double BaseSpeed = spriteBagData.GetStatistic(SpriteStatistic.Speed);
    
    public readonly double BaseAttack = spriteBagData.GetStatistic(SpriteStatistic.Attack);
    
    public readonly double BaseDefense = spriteBagData.GetStatistic(SpriteStatistic.Defense);
    
    public readonly double BaseSpecialAttack = spriteBagData.GetStatistic(SpriteStatistic.SpecialAttack);
    
    public readonly double BaseSpecialDefense = spriteBagData.GetStatistic(SpriteStatistic.SpecialDefense);

}