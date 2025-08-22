using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.effect.sub.weather.sub;

public sealed class SubDay : SubWeather{
    
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target)
    {
        var spriteType = user.ActiveSprite.OriginalSprite.SpriteType;
        if (spriteType == SpriteType.Grass || spriteType == SpriteType.Light) {
            user.ActiveSprite.CurrentDamageK.Add(1.35);
        }
    }
    
    private SubDay() : base("晴天", "草系和光系精灵技能伤害提高35%") {
    }
        
    public static readonly SubDay Instance = new ();
}