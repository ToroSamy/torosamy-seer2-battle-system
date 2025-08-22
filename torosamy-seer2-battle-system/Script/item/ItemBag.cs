using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.item;

public sealed class ItemBag  {
    public Dictionary<AngerItem.Type, int> AngerItems = new();
    public Dictionary<HealthItem.Type, int> HealthItems = new();

    public ItemBag(JsonElement root) {
        var index = 0;
        foreach (JsonElement jsonElement in root.GetProperty("anger_item").EnumerateArray()) {
            AngerItems[(AngerItem.Type)index ++ ] = jsonElement.GetInt32();
        }

        index = 0;
        foreach (JsonElement jsonElement in root.GetProperty("health_item").EnumerateArray()) {
            HealthItems[(HealthItem.Type)index ++ ] = jsonElement.GetInt32();
        }
    }
}