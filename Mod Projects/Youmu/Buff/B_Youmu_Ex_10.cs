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
	/// 「待宵反射卫星斩」
	/// </summary>
    public class B_Youmu_Ex_10:Buff, IP_TargetedAlly, IP_TurnEnd, IP_PlayerTurn
    {
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_10_0").Effect_Target.DMG_Per)).ToString()).Replace("&b", this.StackNum.ToString());
            }
            return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 80f)).ToString()).Replace("&b", "1");
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            //Debug.Log("开始反击");  
            foreach (BattleChar SaveTarget in SaveTargets)
            {
                if (SaveTarget.Info.Ally)
                {
                    this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                    //Debug.Log("找到反击目标");
                    Skill skill2 = Skill.TempSkill("S_Youmu_Ex_10_0", this.BChar, this.BChar.MyTeam);
                    skill2.PlusHit = true;
                    skill2.FreeUse = true;
                    for (int i = 0; i < this.StackNum; i++)
                    {
                        yield return new WaitForSecondsRealtime(0.2f);
                        BChar.ParticleOut(skill2, Attacker);
                        //Debug.Log("反击1次");
                    }
                    yield return new WaitForSecondsRealtime(0.2f);
                    //if (this.BChar.BuffFind("B_Youmu_SC", true))
                    //{
                    //    this.BChar.BuffRemove("B_Youmu_SC", true);
                    //}
                    break;
                }
            }
        }
        //public IEnumerator Remove()
        //{
        //    yield return null;
        //    //Debug.Log("符卡释放结束");
        //    if (this.BChar.BuffFind("B_Youmu_SC", true))
        //    {
        //        this.BChar.BuffRemove("B_Youmu_SC", true);
        //    }
        //    yield break;
        //}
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
        //            if (SkillD.MySkill.KeyID == "S_Youmu_Ex_10")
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
        bool turnEnd = false;
        public void Turn()
        {
            turnEnd = false;
        }
        public void TurnEnd()
        {
            if ((this.BChar?.BuffReturn("B_Youmu_P") as B_Youmu_P)?.Spell_Card_Check(this.StackNum) ?? false && !turnEnd)
            {
                EX_ability_Youmu.SpellCardChange(-this.StackNum, this.BChar);
                foreach (StackBuff buff in this.StackInfo)
                {
                    buff.RemainTime += 1;
                }
                //this.LifeTime += 1;
                turnEnd = true;
            }
        }
    }
}