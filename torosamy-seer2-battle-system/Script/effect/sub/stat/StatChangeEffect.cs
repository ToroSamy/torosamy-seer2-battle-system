using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;
using torosamy_seer2_battle_system.Script.sprite.original;

namespace torosamy_seer2_battle_system.Script.effect.sub;

public sealed class StatChangeEffect(SpriteStatistic type, int level) : SubEffect(EffectType.Stat) {
    
    public readonly int Level = level;
    
    public readonly SpriteStatistic SpriteStatistic = type;
    

    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        SpriteBattleData battleData = user.ActiveSprite;

        int resultStatChange = battleData.StatChanges[SpriteStatistic] + Level;

        if (resultStatChange >= 6) {
            battleData.StatChanges[SpriteStatistic] = 6;
            return;
        }
        
        if (resultStatChange <= -6) {
            battleData.StatChanges[SpriteStatistic] = -6;
            return;
        }

        battleData.StatChanges[SpriteStatistic] = resultStatChange;

    }

}