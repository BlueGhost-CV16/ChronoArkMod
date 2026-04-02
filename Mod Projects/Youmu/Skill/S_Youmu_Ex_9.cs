using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
namespace Youmu
{
    /// <summary>
    /// 断灵剑「成佛得脱斩」
    /// 此技能如果没暴击时，将造成痛苦伤害。相反，将无视敌人的防御力并造成20%额外伤害
    /// </summary>
    public class S_Youmu_Ex_9 : S_Youmu_9, IP_ChangeDamageState, IP_DamageChange
    {
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_9" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(3, this.BChar);
            }
            return true;
        }
        public new void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (SP.SkillData.MySkill.KeyID == "S_Youmu_Ex_9" && Cri == false)
            {
                ToPain = true;
            }
        }
        public new int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.MySkill.KeyID == "S_Youmu_Ex_9" && Cri == true)
            {
                PlusSkillStat.Penetration = 100f;
                float Dmg = Damage * 1.4f;
                return (int)Dmg;
            }
            else
            {
                return Damage;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_9")
            {
                //EX_ability_Youmu.SpellCardChange(3, this.BChar);
                this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                BattleSystem.DelayInputAfter(Remove());
            }
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
        }
        public IEnumerator Remove()
        {
            yield return null;
            //EX_ability_Youmu.SpellCardChange(3, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 3));
            //Debug.Log("符卡释放结束");
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
            yield break;
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            //if (this.BChar.BuffFind("B_Youmu_SC", true))
            //{
            //    this.BChar.BuffRemove("B_Youmu_SC", true);
            //}
        }
    }
}