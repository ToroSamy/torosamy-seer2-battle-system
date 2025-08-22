using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using torosamy_seer2_battle_system.Script.item;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;
using torosamy_seer2_battle_system.Script.sub.feiyite;
using torosamy_seer2_battle_system.Script.sub.laaoye;

namespace torosamy_seer2_battle_system.Script.player;

public class Player {
    private const string FilePath = "torosamy_seer2_battle_system.Resource.player.";
    
    private const int MaxSprites = 6;
    
    private const int MinSprites = 1;

    public static List<Player?> Players = LoadFromResource();
    
    public readonly long Id;

    public ItemBag ItemBag;

    public readonly List<SpriteBagData> Sprites;
    
    public Player(JsonElement root) {
        Id = root.GetProperty("id").GetInt64();
        
        ItemBag = new ItemBag(root);
        Sprites = new();

        foreach (var sprite in root.GetProperty("sprites").EnumerateArray()) {
            Sprites.Add(new SpriteBagData(sprite));
        }
    }

    public static Player? FindPlayer(long id) {
        foreach (var player in Players) {
            if (player.Id == id) {
                return player;
            }
        }

        return null;
    }
   
    public static List<Player?> LoadFromResource() {
        List<Player?> players = new();
        
        string? dllDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrEmpty(dllDir)) {
            return players;
        }
        
        string resourceDir = Path.Combine(dllDir, "Resource", "player");
        if (!Directory.Exists(resourceDir)) {
            return players;
        }
        
        foreach (var file in Directory.EnumerateFiles(resourceDir, "*.json", SearchOption.AllDirectories)) {
            string json = File.ReadAllText(file);
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            players.Add(new Player(root));
        }

        return players;
    }
    public bool AddSprite(SpriteBagData sprite) {
        if (Sprites.Count >= MaxSprites) {
            return false;
        }

        if (sprite == null) {
            return false;
        }

        Sprites.Add(sprite);
        return true;
    }


    public bool SetActiveSprite(int index) {
        if (index < 0 || index > Sprites.Count) return false;

        if (0 == index) {
            return true;
        }

        SpriteBagData sprite = Sprites[index];
        Sprites.RemoveAt(index);
        Sprites.Insert(0, sprite);
        
        return true;
    }
    
    public bool RemoveSprite(SpriteBagData sprite) {
        if (Sprites.Count <= MinSprites) {
            return false;
        }
        
        return Sprites.Remove(sprite);
    }
}