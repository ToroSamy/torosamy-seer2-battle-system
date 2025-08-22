using torosamy_seer2_battle_system.Script.battle;
using torosamy_seer2_battle_system.Script.battle.single;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.sprite;

namespace torosamy_seer2_battle_system.Script.effect.sub.status.sub;

public sealed class Frostbite(int duration) : 
    SubStatus("冻伤", "每回合损失最大体力的1/16, 特殊招式伤害减半", StatusCondition.Frostbite, duration) {
   
    public override void Execute(SubSkill skill, PublicBattleData publicBattleData, SinglePlayerBattleData owner, SinglePlayerBattleData target) {
        if (Duration <= 0) return;

        SpriteBattleData ownerData = owner.ActiveSprite;

        ownerData.ReduceCurrentHealth(ownerData.MaxHealth / 16);
        
        if (skill.SkillType == SkillType.Special) {
            ownerData.CurrentDamageK.Add(0.5);
        }
    }
}