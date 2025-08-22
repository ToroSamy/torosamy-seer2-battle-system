using System.Collections.Generic;

namespace torosamy_seer2_battle_system.Script.sprite.original;

public sealed class SpriteType  {
    public enum Type {
        Normal,
        Fire,
        Water,
        Grass,
        Electric,
        Ice,
        Fighting,
        Star,
        Ground,
        Flying,
        Psychic,
        Bug,
        Sand,
        Light,
        Dragon,
        Wind,
        Dark,
        Mystical,
        King
    }
    
    public Type type { get; }
    
    public string label { get; }
    private static readonly Dictionary<Type, Dictionary<Type, float>> ATTACK_EFFECTS = new() { 
        { Type.Fire, new Dictionary<Type, float> {
                { Type.Grass, 2.0f },
                { Type.Wind, 2.0f },
                { Type.Bug, 2.0f },
                { Type.Ice, 2.0f },
                { Type.Fire, 0.5f },
                { Type.Water, 0.5f },
                { Type.Dragon, 0.5f },
                { Type.Fighting, 0.5f },
                { Type.Sand, 0.5f },
                { Type.Star, 0.5f },
                { Type.King, 0.75f}
            } },
        { Type.Mystical, new Dictionary<Type, float> {
            { Type.Bug, 2.0f },
            { Type.Sand, 2.0f },
            { Type.Flying, 2.0f },
            {Type.Star, 0.5f},
            {Type.Mystical, 0.5f},
            {Type.Ground, 0.5f},
            {Type.Dragon, 0.5f},
            {Type.Fighting, 0.5f},
            { Type.King, 0.75f}
        }  },
        { Type.Normal, new Dictionary<Type, float>() {
            { Type.King, 0.75f}
        } },
        { Type.Water,new Dictionary<Type, float> {
            { Type.Fire, 2.0f },
            { Type.Ground, 2.0f },
            { Type.Dark, 2.0f },
            { Type.Water, 0.5f },
            { Type.Grass, 0.5f },
            { Type.Mystical, 0.5f },
            { Type.Sand, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Grass,new Dictionary<Type, float> {
            { Type.Water, 2.0f },
            { Type.Sand, 2.0f },
            { Type.Light, 2.0f },
            { Type.Grass, 0.5f },
            { Type.Fire, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Bug, 0.5f },
            { Type.Fighting, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Electric,new Dictionary<Type, float> {
            { Type.Dark, 2.0f },
            { Type.Flying, 2.0f },
            { Type.Water, 2.0f },
            { Type.Electric, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Mystical, 0.5f },
            { Type.Grass, 0.5f },
            { Type.Star, 0.5f },
            { Type.Ground, 0.0f },
            { Type.King, 0.75f}
        }  },
        { Type.Ice, new Dictionary<Type, float> {
            { Type.Ground, 2.0f },
            { Type.Wind, 2.0f },
            { Type.Flying, 2.0f },
            { Type.Water, 0.5f },
            { Type.Bug, 0.5f },
            { Type.Fire, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Fighting, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Fighting,new Dictionary<Type, float> {
            { Type.Dragon, 2.0f },
            { Type.Ice, 2.0f },
            { Type.Bug, 2.0f },
            { Type.Wind, 0.5f },
            { Type.Psychic, 0.5f },
            { Type.Water, 0.5f },
            { Type.Fighting, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Star, new Dictionary<Type, float> {
            { Type.Dragon, 2.0f },
            { Type.Dark, 2.0f },
            { Type.Bug, 2.0f },
            { Type.Ground, 2.0f },
            { Type.Light, 2.0f },
            { Type.Sand, 2.0f },
            { Type.Fire, 0.5f },
            { Type.Fighting, 0.5f },
            { Type.Electric, 0.5f },
            { Type.Star, 0.5f },
            { Type.Water, 0.5f },
            { Type.Psychic, 0.5f },
            { Type.Mystical, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Flying, 0.5f },
            { Type.Grass, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Ground,new Dictionary<Type, float> {
            { Type.Electric, 2.0f },
            { Type.Fire, 2.0f },
            { Type.Light, 2.0f },
            { Type.Star, 2.0f },
            { Type.Psychic, 0.5f },
            { Type.Dark, 0.5f },
            { Type.Grass, 0.5f },
            { Type.Mystical, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Dragon, 0.5f },
            { Type.Flying, 0.0f},
            { Type.King, 0.75f}
        }  },
        { Type.Flying,new Dictionary<Type, float> {
            { Type.Grass, 2.0f },
            { Type.Ground, 2.0f },
            { Type.Bug, 2.0f },
            { Type.Electric, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Dragon, 0.5f },
            { Type.Light, 0.5f },
            { Type.Dark, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Psychic,new Dictionary<Type, float> {
            { Type.Mystical, 2.0f },
            { Type.Wind, 2.0f },
            { Type.Fighting, 2.0f },
            { Type.Psychic, 0.5f },
            { Type.Electric, 0.5f },
            { Type.Bug, 0.5f },
            { Type.Ground, 0.5f },
            { Type.Light, 0.5f },
            { Type.Star, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Bug, new Dictionary<Type, float> {
            { Type.Star, 2.0f },
            { Type.Psychic, 2.0f },
            { Type.Grass, 2.0f },
            { Type.Dragon, 2.0f },
            { Type.Fire, 0.5f },
            { Type.Fighting, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Dark, 0.5f },
            { Type.Flying, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Sand,new Dictionary<Type, float> {
            { Type.Fire, 2.0f },
            { Type.Star, 2.0f },
            { Type.Electric, 2.0f },
            { Type.Mystical, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Flying, 0.5f },
            { Type.Grass, 0.5f },
            { Type.Sand, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Light, new Dictionary<Type, float> {
            { Type.Psychic, 2.0f },
            { Type.Dark, 2.0f },
            { Type.Star, 2.0f },
            { Type.Mystical, 2.0f },
            { Type.Sand, 0.5f },
            { Type.Bug, 0.5f },
            { Type.Light, 0.5f },
            { Type.Ice, 0.5f },
            { Type.Grass, 0.0f },
            { Type.King, 0.75f}
        }  },
        { Type.Dragon, new Dictionary<Type, float> {
            { Type.Star, 2.0f },
            { Type.Mystical, 2.0f },
            { Type.Ice, 2.0f },
            { Type.Water, 2.0f },
            { Type.Electric, 0.5f },
            { Type.Psychic, 0.5f },
            { Type.Dark, 0.5f },
            { Type.Flying, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.Wind, new Dictionary<Type, float> {
            { Type.Ground, 2.0f },
            { Type.Fighting, 2.0f },
            { Type.Sand, 2.0f },
            { Type.Star, 0.5f },
            { Type.Mystical, 0.5f },
            { Type.Flying, 0.5f },
            { Type.Wind, 0.5f },
            { Type.Dragon, 0.5f },
            { Type.Ice, 0.0f },
            { Type.King, 0.75f}
        }  },
        { Type.Dark,new Dictionary<Type, float> {
            { Type.Dragon, 2.0f },
            { Type.Dark, 2.0f },
            { Type.Psychic, 2.0f },
            { Type.Star, 2.0f },
            { Type.Bug, 0.5f },
            { Type.Ground, 0.5f },
            { Type.Light, 0.5f },
            { Type.Water, 0.5f },
            { Type.King, 0.75f}
        }  },
        { Type.King, new Dictionary<Type, float> {
            { Type.Normal, 1.25f },
            { Type.Fire, 1.25f },
            { Type.Water, 1.25f },
            { Type.Grass, 1.25f },
            { Type.Electric, 1.25f },
            { Type.Ice, 1.25f },
            { Type.Fighting, 1.25f },
            { Type.Star, 1.25f },
            { Type.Ground, 1.25f },
            { Type.Flying, 1.25f },
            { Type.Psychic, 1.25f },
            { Type.Bug, 1.25f },
            { Type.Sand, 1.25f },
            { Type.Light, 1.25f },
            { Type.Dragon, 1.25f },
            { Type.Wind, 1.25f },
            { Type.Dark, 1.25f },
            { Type.Mystical, 1.25f },
            { Type.King, 0.5f}
        }  }
    };

    public Dictionary<Type, float> attackEffects { get; }

    private SpriteType(Type type, string label) {
        this.type = type;
        this.label = label;
        this.attackEffects = ATTACK_EFFECTS[type];
    }
    private static readonly Dictionary<Type, SpriteType> Types = new() {
        { Type.Normal,Normal},
        { Type.Fire,Fire},
        { Type.Water,Water},
        { Type.Grass,Grass},
        { Type.Electric,Electric},
        { Type.Ice,Ice},
        { Type.Fighting,Fighting},
        { Type.Star,Star},
        { Type.Ground,Ground},
        { Type.Flying,Flying},
        { Type.Psychic,Psychic},
        { Type.Bug,Bug},
        { Type.Sand,Sand},
        { Type.Light,Light},
        { Type.Dragon,Dragon},
        { Type.Wind,Wind},
        { Type.Dark,Dark},
        { Type.Mystical,Mystical},
        { Type.King,King}
    };
    
    public static SpriteType GetType(Type nature) {
        return Types.GetValueOrDefault(nature, Normal);
    }
    
    public static readonly SpriteType Fire = new(Type.Fire, "火");
    public static readonly SpriteType Water = new(Type.Water, "水");
    public static readonly SpriteType Grass = new(Type.Grass, "草");
    public static readonly SpriteType Flying = new(Type.Flying, "飞行");
    public static readonly SpriteType Electric = new(Type.Electric, "电");
    public static readonly SpriteType Dragon = new(Type.Dragon, "龙");
    public static readonly SpriteType Mystical = new(Type.Mystical, "神秘");
    public static readonly SpriteType Light = new(Type.Light, "光");
    public static readonly SpriteType Wind = new(Type.Wind, "风");
    public static readonly SpriteType Ground = new(Type.Ground, "地面");
    public static readonly SpriteType Bug = new(Type.Bug, "虫");
    public static readonly SpriteType Normal = new(Type.Normal, "普通");
    public static readonly SpriteType Ice = new(Type.Ice, "冰");
    public static readonly SpriteType Fighting = new(Type.Fighting, "战斗");
    public static readonly SpriteType Dark = new(Type.Dark, "暗影");
    public static readonly SpriteType Psychic = new(Type.Psychic, "超能");
    public static readonly SpriteType Sand = new(Type.Sand, "沙漠");
    public static readonly SpriteType Star = new(Type.Star, "特质");
    public static readonly SpriteType King = new(Type.King, "精灵王");
}