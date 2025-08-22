using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.effect.sub.skills;

public abstract class SubSkill(
    int priority,
    int anger, 
    int power, 
    int hitRate,
    SkillType skillType, 
    SpriteType spriteType, 
    string name, 
    string description) : SubEffect(EffectType.Skill) {
    public readonly int HitRate = hitRate;
    
    public readonly int Priority = priority;
    
    public readonly string Name = name;

    public readonly string Description = description;

    public readonly SpriteType SpriteType = spriteType;
    
    public readonly SkillType SkillType = skillType;

    public readonly int Power = power;

    public readonly int Anger = anger;
    
    public abstract override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target);
}

public enum SkillType {
    Physical,
    Special,
    Change
}