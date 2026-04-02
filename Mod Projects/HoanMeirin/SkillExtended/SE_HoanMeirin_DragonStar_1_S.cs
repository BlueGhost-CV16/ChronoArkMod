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
namespace HoanMeirin
{
    public class SE_HoanMeirin_DragonStar_1_S: BuffSkillExHand//, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusSkillPerFinal.Damage = 50;
        }
        public override void SkillUseHand(BattleChar Target)
        {
            base.SkillUseHand(Target);
            this.flag = true;
            BattleSystem.DelayInput(this.Del());
        }
        //public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        //{
        //    this.OnePassive = true;
        //    if (SkillD.IsDamage)
        //    {
        //        return Damage + BattleChar.CalculationResult((float)this.MySkill.TargetDamageOriginal, 50, 0);
        //    }
        //    else
        //    {
        //        return Damage;
        //    }
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (!this.flag)
            {
                this.PlusSkillPerFinal.Damage = 0;
                //this.PlusSkillPerFinal.Heal = 0;
            }
            //if (SkillD.IsDamage)
            //{
            //    BattleSystem.DelayInputAfter(this.Del());
            //}
        }
        private IEnumerator Del()
        {
            //yield return new WaitForFixedUpdate();
            this.MainBuff.SelfDestroy(false);
            yield break;
        }
        private bool flag;
    }
}