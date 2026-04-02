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
namespace AkiSister
{
	/// <summary>
	/// 秋符「秋水的离声」
	/// 重复释放手牌中「收实者的梨樱草」的数量的次数。
	/// </summary>
    public class S_AkiMinoriko_3 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //int num = 0;
            while (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true).Count != 0 && Targets[0].BuffReturn("B_AkiMinoriko_P_S")?.StackNum >= 2)
            {
                Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true).Random(this.BChar.GetRandomClass().Main).SelfDestroy();
                Targets[0].BuffReturn("B_AkiMinoriko_P_S").SelfStackDestroy();
                Targets[0].BuffReturn("B_AkiMinoriko_P_S").SelfStackDestroy();
            }
            //for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            //{
            //    if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == "S_AkiMinoriko_P")
            //    {
            //        num++;
            //    }
            //}
            //for (int i = 0; i < num; i++)
            //{
            //    BattleSystem.DelayInput(Plushit(Targets));
            //}
        }
        //public IEnumerator Plushit(List<BattleChar> Targets)
        //{
        //    yield return new WaitForSecondsRealtime(0.1f);
        //    //if (!Targets[0].IsDead)
        //    //{
        //    //    this.BChar.ParticleOut(MySkill, MySkill, Targets[0]);
        //    //}
        //    if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
        //    {
        //        this.BChar.ParticleOut(MySkill, MySkill, Targets[0]);
        //    }
        //}
    }
}