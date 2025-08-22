using System;
using System.Collections.Generic;
using torosamy_seer2_battle_system.Script.effect;
using torosamy_seer2_battle_system.Script.effect.sub.mark;
using torosamy_seer2_battle_system.Script.effect.sub.weather;
using torosamy_seer2_battle_system.Script.effect.sub.weather.sub;

namespace torosamy_seer2_battle_system.Script.battle;


public sealed class PublicBattleData {
    //天气
    public SubWeather Weather = DefaultWeather.Instance;
    //回合数
    public int Rounds = 1;
    //公共的印记
    public List<SubMark> PublicMarks { get; } = new();

    public List<string> Logs = new();
}