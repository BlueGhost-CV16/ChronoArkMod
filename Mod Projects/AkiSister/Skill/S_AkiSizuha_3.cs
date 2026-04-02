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
	/// 秋符「秋风的骑袭」
	/// 重复释放手牌中拥有「红叶标记」的技能数量的次数（不包括该技能）。
	/// </summary>
    public class S_AkiSizuha_3 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //int num = 0;
            //for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            //{
            //    if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == "S_AkiSizuha_P")
            //    {
            //        num++;
            //    }
            //}
            //for (int i = 0; i < num; i++)
            List<BattleChar> BattleTeamList = new List<BattleChar>();
            BattleTeamList.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            BattleTeamList.Remove(this.BChar);
            BattleTeamList.Random(this.BChar.GetRandomClass().Main).BuffAdd("B_AkiSizuha_P_S", this.BChar);
            if (this.BChar.BuffReturn("B_AkiSizuha_P_S")?.StackNum >= 2)
            {
                this.BChar.BuffReturn("B_AkiSizuha_P_S")?.SelfStackDestroy();
                this.BChar.BuffReturn("B_AkiSizuha_P_S")?.SelfStackDestroy();
                BattleSystem.DelayInput(Plushit(Targets));
            }
        }
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (!Targets[0].IsDead)
            {
                this.BChar.ParticleOut(MySkill, MySkill, Targets[0]);
            }
            else if (Targets[0].MyTeam.AliveChars.Count != 0)
            {
                this.BChar.ParticleOut(MySkill, MySkill, Targets[0].MyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main));
            }
            List<BattleChar> BattleTeamList = new List<BattleChar>();
            BattleTeamList.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            BattleTeamList.Remove(this.BChar);
            BattleTeamList.Random(this.BChar.GetRandomClass().Main).BuffAdd("B_AkiSizuha_P_S", this.BChar);
            if (this.BChar.BuffReturn("B_AkiSizuha_P_S")?.StackNum >= 2)
            {
                this.BChar.BuffReturn("B_AkiSizuha_P_S")?.SelfStackDestroy();
                this.BChar.BuffReturn("B_AkiSizuha_P_S")?.SelfStackDestroy();
                BattleSystem.DelayInput(Plushit(Targets));
            }
        }
    }
}