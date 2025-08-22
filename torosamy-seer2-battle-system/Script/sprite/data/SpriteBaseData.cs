using System;
using System.Collections.Generic;
using System.Text.Json;
using torosamy_seer2_battle_system.Script.sprite.data.davids;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.sprite.data;

public sealed class SpriteBaseData{
    //学习力(基础点数)
    public Dictionary<SpriteStatistic, int> BasePoints = new();
    //资质(个体)
    public Dictionary<SpriteStatistic, int> IndividualValues = new();
    //性格
    public SpriteNature Nature;
    //性别
    public readonly SpriteGender Gender;
    //有无勋章
    public bool Badged;
    //经验条
    public int Experience;
    
    //星魂 TODO
    public SpriteDavidsData SpriteDavidsData;

    public SpriteBaseData(JsonElement root) {
        int index = 0;
        foreach (var element in root.GetProperty("base_points").EnumerateArray()) {
            BasePoints[(SpriteStatistic)index++] = element.GetInt32();
        }
        index = 0;
        foreach (var element in root.GetProperty("individual_values").EnumerateArray()) {
            IndividualValues[(SpriteStatistic)index++] = element.GetInt32();
        }
        Nature = SpriteNature.GetNature((SpriteNature.Nature)root.GetProperty("nature").GetInt32());
        Gender = (SpriteGender)root.GetProperty("gender").GetInt32();
        Badged = root.GetProperty("badged").GetBoolean();
        Experience = root.GetProperty("experience").GetInt32();
    }
    
    public int GetLevel() {
        //TODO
        return 100;
    }
}