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
	/// 反射下界斩
	/// </summary>
    public class B_Youmu_10:Buff, IP_TargetedAlly
    {
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_10_0").Effect_Target.DMG_Per)).ToString());
            }
            return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 55f)).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            foreach (BattleChar SaveTarget in SaveTargets)
            {
                if (SaveTarget.Info.Ally)
                {
                    Skill skill2 = Skill.TempSkill("S_Youmu_10_0", this.BChar, this.BChar.MyTeam);
                    skill2.PlusHit = true;
                    skill2.FreeUse = true;
                    for (int i = 0; i < this.StackNum; i++)
                    {
                        //yield return new WaitForSecondsRealtime(0.2f);
                        BChar.ParticleOut(skill2, Attacker);
                        yield return new WaitForSecondsRealtime(0.2f);
                    }
                    yield return new WaitForSecondsRealtime(0.2f);
                    break;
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