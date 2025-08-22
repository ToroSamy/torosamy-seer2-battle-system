namespace torosamy_seer2_battle_system.Script.effect;

public class EffectExecutor(SubEffect effect, Timing timing, EffectSource source, int priority){
    public SubEffect Effect = effect;
    public readonly Timing Timing = timing;
    public readonly EffectSource Source = source;
    public readonly int Priority = priority;
}

public enum EffectSource {
    Skill,
    Weather,
    Badge,
    Ability,
    Mark,
    Status
}