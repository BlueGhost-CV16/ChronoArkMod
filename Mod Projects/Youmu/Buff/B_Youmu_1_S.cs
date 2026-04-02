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
    /// 协同攻击
    /// 使用自身的固定能力时，向追加释放1次“半灵冲撞”。
    /// </summary>
    public class B_Youmu_1_S : Buff, IP_SkillUse_BasicSkill
    {
        public void SkillUseBasicSkill(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                BattleSystem.DelayInput(PlusHit());
            }
        }
        private IEnumerator PlusHit()
        {
            yield return new WaitForSecondsRealtime(0.1f);
            Skill halfsoul = Skill.TempSkill("S_Youmu_P_0", this.BChar, this.BChar.MyTeam);
            //halfsoul.isExcept = true;
            halfsoul.PlusHit = true;
            halfsoul.FreeUse = true;
            List<BattleChar> SaveTarget = new List<BattleChar>();
            //foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
            //{
            //    if (bc.BuffFind("B_Youmu_1"))
            //    {
            //        SaveTarget.Add(bc);
            //    }
            //}
            foreach (BattleChar bc in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (bc.BuffFind("B_Youmu_1"))
                {
                    SaveTarget.Add(bc);
                }
            }
            if (SaveTarget.Count == 0)
            {
                this.BChar.ParticleOut(halfsoul, this.BChar.BattleInfo.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            else
            {
                this.BChar.ParticleOut(halfsoul, SaveTarget.Random(this.BChar.GetRandomClass().Main));
            }
            yield break;
        }
    }
}