using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect.sub.weather;




public abstract class SubWeather(string name, string description) : SubEffect(EffectType.Weather) {
    public string Name = name;

    public string Description = description;

    public abstract override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target);
}