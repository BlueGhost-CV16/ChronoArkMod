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
	/// <summary>
	/// 闪避率上升
	/// </summary>
    public class B_HoanMeirin_6_S : Buff, IP_TargetedAlly
    {
        public override string DescExtended()
        {
            return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 40f)).ToString()).Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, 70f)).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            if (!this.BChar.BuffFind("B_HoanMeirin_P"))
            {
                yield break;
            }
            bool Target_Ally = false;
            bool Target_BChar = false;
            foreach (BattleChar SaveTarget in SaveTargets)
            {
                if (SaveTarget.Info.Ally && !Target_Ally)
                {
                    Target_Ally = true;
                }
                if (SaveTarget == this.BChar && !Target_BChar)
                {
                    Target_BChar = true;
                }
            }
            if (Target_Ally)
            {
                if (Target_BChar)
                {
                    Skill skill2 = Skill.TempSkill("S_HoanMeirin_6_0", this.BChar, this.BChar.MyTeam);
                    skill2.PlusHit = true;
                    skill2.FreeUse = true;
                    for (int i = 0; i < this.StackNum; i++)
                    {
                        //yield return new WaitForSecondsRealtime(0.2f);
                        BChar.ParticleOut(skill2, Attacker);
                        yield return new WaitForSecondsRealtime(0.2f);
                    }
                    yield return new WaitForSecondsRealtime(0.2f);
                    yield break;
                }
                else
                {
                    Skill skill2 = Skill.TempSkill("S_HoanMeirin_6_1", this.BChar, this.BChar.MyTeam);
                    skill2.PlusHit = true;
                    skill2.FreeUse = true;
                    for (int i = 0; i < this.StackNum; i++)
                    {
                        //yield return new WaitForSecondsRealtime(0.2f);
                        BChar.ParticleOut(skill2, Attacker);
                        yield return new WaitForSecondsRealtime(0.2f);
                    }
                    yield return new WaitForSecondsRealtime(0.2f);
                    yield break;
                }
            }
        }
        //public int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12 && BattleSystem.instance != null)
        //    {
        //        this.Fixed_count = 0;
        //        int find_count = 0;
        //        foreach (Skill SkillD in BattleSystem.instance.AllyTeam.Skills)
        //        {
        //            if (SkillD.MySkill.KeyID == "S_Youmu_10")
        //            {
        //                find_count += 1;
        //            }
        //        }
        //        if (find_count < this.StackNum)
        //        {
        //            for (int i = 0; i < this.StackNum - find_count; i++)
        //            {
        //                this.SelfStackDestroy();
        //            }
        //        }
        //    }
        //}
    }
}