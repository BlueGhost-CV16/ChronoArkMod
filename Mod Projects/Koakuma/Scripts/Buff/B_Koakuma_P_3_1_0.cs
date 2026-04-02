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
namespace Koakuma
{
    /// <summary>
    /// 幽灵虚弱
    /// 对&a以外的目标造成的伤害与治疗效果减半。
    /// </summary>
    public class B_Koakuma_P_3_1_0 : Buff, IP_HealChange, IP_DamageChange
    {
        public int Count = 5;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusPerStat.Damage = -30;
            this.PlusPerStat.Heal = -30;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Usestate_F.Info.Name.ToString()).Replace("&b", this.Count.ToString());
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (Healer == this.BChar && HealedChar != this.Usestate_F)
            {
                HealNum /= 2;
            }
            if (HealedChar == this.BChar && Healer != this.Usestate_F)
            {
                Count--;
                if (Count <= 0)
                {
                    this.SelfDestroy();
                }
            }
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            int result = Damage;
            if (SkillD.Master == this.BChar && Target != this.Usestate_F)
            {
                result /= 2;
            }
            return result;
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            BattleSystem.DelayInput(this.Revive());
        }
        public IEnumerator Revive()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            foreach (Skill skill in this.BChar.Skills)
            {
                Skill skill1 = skill.CloneSkill(false, null, skill.AllExtendeds);
                BattleSystem.DelayInput(BasicMethods.CustomMethods.I_SkillBackToDeck(
                  skill1, RandomManager.RandomInt(this.BChar.GetRandomClass().Main, 0, BattleSystem.instance.AllyTeam.Skills_Deck.Count)));
            }
            yield return new WaitForFixedUpdate();
        }
    }
}