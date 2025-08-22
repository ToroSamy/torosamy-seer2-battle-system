using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect.sub.mark;

public abstract class SubMark(
    int id,
    int count,
    int duration, 
    string name, 
    string description) : SubEffect(EffectType.Mark) {
    public int Count = count;
    
    public readonly int Id = id;
    
    public readonly string Name = name;

    public readonly string Description = description;

    //-1 永久有效
    public int Duration = duration;
    
    public abstract override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData owner, SinglePlayerBattleData target);
}