using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite.data;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.sprite;

public sealed class SpriteBagData {
    public readonly OriginalSprite OriginalSprite;

    public readonly SpriteBaseData SpriteBaseData;

    public readonly List<SubSkill> BattleSkills = [];

    public SpriteBagData(JsonElement root) {
        OriginalSprite = OriginalSprite.OriginalSprites[root.GetProperty("id").GetInt64()];

        SpriteBaseData = new SpriteBaseData(root);

        foreach (JsonElement jsonElement in root.GetProperty("battle_skill").EnumerateArray()) {
            BattleSkills.Add(OriginalSprite.SkillsCanLearnable[jsonElement.GetInt32()]);
        }
    }
    
    public double GetStatistic(SpriteStatistic statistic) {
        var leftBasePoint = (OriginalSprite.SpeciesStrength[statistic] + SpriteBaseData.IndividualValues[statistic]) * 2;
        var rightBasePoint = (int)Math.Sqrt(SpriteBaseData.BasePoints[statistic]) / 4;
        var basePoint = (leftBasePoint + rightBasePoint) * SpriteBaseData.GetLevel() / 100;
        
        if (SpriteStatistic.Health == statistic) {
            return basePoint + SpriteBaseData.GetLevel() + 10;
        }
    
        return basePoint + 5;
    }
}