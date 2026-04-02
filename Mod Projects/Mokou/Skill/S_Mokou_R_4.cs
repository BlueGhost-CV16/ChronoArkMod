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
namespace Mokou
{
	/// <summary>
	/// 时效「月岩笠的诅咒」
	/// 若目标抵抗了该技能的“「月岩笠的诅咒」”减益，在弃牌库中生成“时效「月岩笠的诅咒」”技能。
	/// </summary>
    public class S_Mokou_R_4:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.flag2 = false;
        }
        public override void SkillUseHand(BattleChar Target)
        {
            this.flag2 = false;
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12)
            {
                this.Fixed_count = 0;
                if (ModManager.IsModEnabled("Youmu") && !this.flag2 && this.MySkill.MyButton != null && !this.MySkill.BasicSkill && !this.MySkill.MyButton.AlreadyWasted)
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
                        if ((BattleSystem.instance.AllyTeam.Skills[j].MySkill.KeyID == "S_Youmu_R_1" || BattleSystem.instance.AllyTeam.Skills[j].MySkill.KeyID == "S_Youmu_Ex_R_1")
                          && (j == num - 1 || j == num + 1))
                        {
                            mynum = j;
                            flag = true;
                            break;
                        }
                    }
                    if (flag)
                    {
                        this.flag2 = true;
                        BattleSystem.DelayInput(this.Effect(num, mynum));
                    }
                }
            }
        }
        public IEnumerator Effect(int Mynum, int Mynum2)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = BattleSystem.instance.AllyTeam.Skills[Mynum];
            Skill skill2 = BattleSystem.instance.AllyTeam.Skills[Mynum2];
            if (Mynum < BattleSystem.instance.AllyTeam.Skills.Count && Mynum2 < BattleSystem.instance.AllyTeam.Skills.Count)
            {
                yield return new WaitForFixedUpdate();
                if (skill.MyButton != null && !skill.MyButton.AlreadyWasted && skill2.MyButton != null && !skill2.MyButton.AlreadyWasted)
                {
                    skill.Except();
                    yield return new WaitForFixedUpdate();
                    skill2.Except();
                }
            }
            List<BattleChar> list = new List<BattleChar>();
            list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == skill.Master)
                {
                    BattleSystem.instance.AllyTeam.Skills.Add(Skill.TempSkill("S_Mokou_R_EX", list[i], this.BChar.MyTeam));
                }
                else if (list[i] == skill2.Master)
                {
                    BattleSystem.instance.AllyTeam.Skills.Add(Skill.TempSkill("S_Youmu_R_EX", list[i], this.BChar.MyTeam));
                }
                yield return new WaitForFixedUpdate();
                BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
            }
            yield break;
        }
        public bool flag2;
    }
}