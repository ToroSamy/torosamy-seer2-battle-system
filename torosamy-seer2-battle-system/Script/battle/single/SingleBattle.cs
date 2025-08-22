using System;
using torosamy_seer2_battle_system.Script.effect.sub.skills;
using torosamy_seer2_battle_system.Script.player;
using torosamy_seer2_battle_system.Script.utils;

namespace torosamy_seer2_battle_system.Script.battle.single;


public sealed class SingleBattle(Player a, Player b) : SubBattle {
    public SinglePlayerBattleData A = new SinglePlayerBattleData(a);
    
    public SinglePlayerBattleData B = new SinglePlayerBattleData(b);

    public bool AFasterB(SubSkill skillA, SubSkill skillB) {
        if (skillA.Priority == skillB.Priority) {
            if (A.ActiveSprite.BaseSpeed > B.ActiveSprite.BaseSpeed) {
                return true;
            }
            
            if(A.ActiveSprite.BaseSpeed < B.ActiveSprite.BaseSpeed) {
                return false;
            }
            return GlobalUtils.GenerateRandomDecimal() > 0.5;
        }

        return skillA.Priority > skillB.Priority;
    }

    public void ExecuteA(SubSkill skillA) {
        if (A.IsHit(skillA, PublicData, B)) {
            A.ApplySkillOnUse(skillA, PublicData);
            A.Execute(skillA, PublicData, B);
                
            A.Damage(skillA, PublicData, B);
        }
        if (A.ActiveSprite.GetCurrentHealth() > 0) {
            A.ApplySkillAfterUse();
            A.Execute(skillA, PublicData, B);
        }
    }
    public void ExecuteB(SubSkill skillB) {
        if (B.IsHit(skillB, PublicData, A)) {
            B.ApplySkillOnUse(skillB, PublicData);
            B.Execute(skillB, PublicData, A);
                
            B.Damage(skillB, PublicData, A);
        }
        if (B.ActiveSprite.GetCurrentHealth() > 0) {
            B.ApplySkillAfterUse();
            B.Execute(skillB, PublicData, A);
        }
    }

}