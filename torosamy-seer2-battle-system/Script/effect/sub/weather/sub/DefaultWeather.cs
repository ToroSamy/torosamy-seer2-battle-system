using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect.sub.weather.sub;

public sealed class DefaultWeather : SubWeather{
    
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData user, SinglePlayerBattleData target) {
        return;
    }
    
    private DefaultWeather() : base("无天气", "无天气效果") {
    }
        
    public static readonly DefaultWeather Instance = new ();
}