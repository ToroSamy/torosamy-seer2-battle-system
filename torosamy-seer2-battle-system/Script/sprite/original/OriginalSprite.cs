using System;
using System.Collections.Generic;
using System.Reflection;
using torosamy_seer2_battle_system.Script.effect;
using torosamy_seer2_battle_system.Script.effect.sub;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.effect.sub.skills.sub;

namespace torosamy_seer2_battle_system.Script.sprite.original;

public abstract class OriginalSprite(
    long numbersID,
    long id,
    string name,
    string description,
    SpriteType spriteType,
    Dictionary<SpriteStatistic, int> speciesStrength,
    SubAbility ability,
    SubBadge badge,
    List<SubSkill> skills)
{
    public static readonly Dictionary<long, OriginalSprite> OriginalSprites = new();


    public readonly long Id = id;
    public readonly long NumbersId = numbersID;
    public readonly string Name = name;
    public readonly string Description = description;
    public readonly SpriteType SpriteType = spriteType;
    public readonly Dictionary<SpriteStatistic, int> SpeciesStrength = speciesStrength;
    public readonly SubAbility SpriteAbility = ability;
    public readonly SubBadge SpriteBadge = badge;
    public readonly List<SubSkill> SkillsCanLearnable = skills;


    static OriginalSprite()
    {
        ForceLoadAllDerived();
    }
    
    public static void ForceLoadAllDerived()
    {
        var asm = typeof(OriginalSprite).Assembly;

        foreach (var t in asm.GetTypes())
        {
            if (t.IsAbstract || !t.IsSubclassOf(typeof(OriginalSprite)))
                continue;

            var instField = t.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
            if (instField?.GetValue(null) is OriginalSprite) continue;

            var instProp = t.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            if (instProp?.GetValue(null) is OriginalSprite) continue;


            var ctor = t.GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null
            );

            if (ctor != null)
            {
                _ = (OriginalSprite)ctor.Invoke(null);
            }

        }
    }
}
