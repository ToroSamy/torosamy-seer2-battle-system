using System.Collections.Generic;

namespace torosamy_seer2_battle_system.Script.sprite.data;

public sealed class SpriteNature
{
    public enum Nature
    {
        Stubborn, Lonely, Frank, Impetuous, Serious, Practical, Shy, Naughty, Brave, Impish, Conservative, Steady, Careless, Quiet, Timid, Optimistic, Irritable, Naive, Daring, Lax, Relaxed, Calm, Prudent, Gentle, Sassy, Bashful
    }
    
    public Nature natrue { get; }
    
    public double[] coefficients { get; }

    public string label { get; }

    private SpriteNature(Nature nature, string label, double[] coefficients) {
        this.coefficients = coefficients;
        this.label = label;
        this.natrue = nature;
    }
    
    private static readonly Dictionary<Nature, SpriteNature> Natures = new() {
        { Nature.Stubborn, Stubborn },
        { Nature.Lonely, Lonely },
        { Nature.Frank, Frank },
        { Nature.Impetuous, Impetuous },
        { Nature.Serious, Serious },
        { Nature.Practical, Practical },
        { Nature.Shy, Shy },
        { Nature.Impish, Impish },
        { Nature.Brave, Brave },
        { Nature.Conservative, Conservative },
        { Nature.Steady, Steady },
        { Nature.Careless, Careless },
        { Nature.Quiet, Quiet },
        { Nature.Timid, Timid },
        { Nature.Optimistic, Optimistic },
        { Nature.Irritable, Irritable },
        { Nature.Naive, Naive },
        { Nature.Daring, Daring },
        { Nature.Naughty, Naughty },
        { Nature.Lax, Lax },
        { Nature.Relaxed, Relaxed },
        { Nature.Calm, Calm },
        { Nature.Prudent, Prudent },
        { Nature.Gentle, Gentle },
        { Nature.Sassy, Sassy },
        { Nature.Bashful, Bashful }
    };
        

    public static SpriteNature GetNature(Nature nature) {
        return Natures.GetValueOrDefault(nature, Bashful);
    }
    
    public static readonly SpriteNature Stubborn = new(Nature.Stubborn, "固执", [1.1, 0.9, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Lonely = new(Nature.Lonely, "孤独", [1.1, 1.0, 1.0, 0.9, 1.0]);
    public static readonly SpriteNature Frank = new(Nature.Frank, "坦率", [1.0, 1.0, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Impetuous = new(Nature.Impetuous, "浮躁", [1.0, 1.0, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Serious = new(Nature.Serious, "认真", [1.0, 1.0, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Practical = new(Nature.Practical, "实干", [1.0, 1.0, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Shy = new(Nature.Shy, "害羞", [1.0, 1.0, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Impish = new(Nature.Impish, "调皮", [1.1, 1.0, 1.0, 0.9, 1.0]);
    public static readonly SpriteNature Brave = new(Nature.Brave, "勇敢", [1.1, 1.0, 1.0, 1.0, 0.9]);
    public static readonly SpriteNature Conservative = new(Nature.Conservative, "保守", [0.9, 1.1, 1.0, 1.0, 1.0]);
    public static readonly SpriteNature Steady = new(Nature.Steady, "稳重", [1.0, 1.1, 1.0, 0.9, 1.0]);
    public static readonly SpriteNature Careless = new(Nature.Careless, "马虎", [1.0, 1.1, 1.0, 1.0, 0.9]);
    public static readonly SpriteNature Quiet = new(Nature.Quiet, "冷静", [1.0, 1.1, 0.9, 1.0, 1.0]);
    public static readonly SpriteNature Timid = new(Nature.Timid, "胆小", [0.9, 1.0, 1.1, 1.0, 1.0]);
    public static readonly SpriteNature Optimistic = new(Nature.Optimistic, "开朗", [1.0, 0.9, 1.1, 1.0, 1.0]);
    public static readonly SpriteNature Irritable = new(Nature.Irritable, "急躁", [1.0, 1.0, 1.1, 0.9, 1.0]);
    public static readonly SpriteNature Naive = new(Nature.Naive, "天真", [1.0, 1.0, 1.1, 1.0, 0.9]);
    public static readonly SpriteNature Daring = new(Nature.Daring, "大胆", [0.9, 1.0, 1.0, 1.1, 1.0]);
    public static readonly SpriteNature Naughty = new(Nature.Naughty, "顽皮", [1.0, 0.9, 1.0, 1.1, 1.0]);
    public static readonly SpriteNature Lax = new(Nature.Lax, "无虑", [1.0, 1.0, 1.0, 1.1, 0.9]);
    public static readonly SpriteNature Relaxed = new(Nature.Relaxed, "悠闲", [1.0, 1.0, 0.9, 1.1, 1.0]);
    public static readonly SpriteNature Calm = new(Nature.Calm, "沉着", [0.9, 1.0, 1.0, 1.0, 1.1]);
    public static readonly SpriteNature Prudent = new(Nature.Prudent, "慎重", [1.0, 0.9, 1.0, 1.0, 1.1]);
    public static readonly SpriteNature Gentle = new(Nature.Gentle, "温顺", [1.0, 1.0, 1.0, 0.9, 1.1]);
    public static readonly SpriteNature Sassy = new(Nature.Sassy, "狂妄", [1.0, 1.0, 0.9, 1.0, 1.1]);
    public static readonly SpriteNature Bashful = new(Nature.Bashful, "害羞", [1.0, 1.0, 1.0, 1.0, 1.0]);
}