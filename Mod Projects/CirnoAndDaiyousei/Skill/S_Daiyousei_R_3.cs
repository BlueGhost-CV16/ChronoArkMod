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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 无名「无名的妖精公主」
	/// </summary>
    public class S_Daiyousei_R_3 : Skill_Extended
    {
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12)
            {
                this.Fixed_count = 0;
                if (!this.flag2 && this.MySkill.MyButton != null && !this.MySkill.BasicSkill && !this.MySkill.MyButton.AlreadyWasted)
                {
                    bool flag = false;
                    int num = -9;
                    for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
                    {
                        if (BattleSystem.instance.AllyTeam.Skills[i] == this.MySkill)
                        {
                            num = i;
                            break;
                        }
                    }
                    int mynum = -9;
                    for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills.Count; j++)
                    {
                        if ((BattleSystem.instance.AllyTeam.Skills[j].MySkill.KeyID == "S_Cirno_R_3")
                          && (j == num - 1 || j == num + 1))
                        {
                            mynum = j;
                            flag = true;
                            break;
                        }
                    }
                    if (flag)
                    {
                        try
                        {
                            this.flag2 = true;
                            BattleSystem.DelayInput(this.Effect(num, mynum));
                        }
                        catch
                        {
                        }
                    }
                }
            }
        }
        public IEnumerator Effect(int Mynum, int Mynum2)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            try
            {
                Skill skill = BattleSystem.instance.AllyTeam.Skills[Mynum];
                Skill skill2 = BattleSystem.instance.AllyTeam.Skills[Mynum2];
                if (Mynum < BattleSystem.instance.AllyTeam.Skills.Count && Mynum2 < BattleSystem.instance.AllyTeam.Skills.Count)
                {
                    if (skill.MyButton != null && !skill.MyButton.AlreadyWasted && skill2.MyButton != null && !skill2.MyButton.AlreadyWasted)
                    {
                        skill.Except();
                        skill2.Except();
                    }
                }
                List<BattleChar> list = new List<BattleChar>();
                list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] == skill.Master)
                    {
                        BattleSystem.instance.AllyTeam.Skills.Add(Skill.TempSkill("S_Daiyousei_R_Ex", list[i], this.BChar.MyTeam));
                    }
                    BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
                }
            }
            catch
            {
            }
            yield break;
        }
        private bool flag2;
    }
}