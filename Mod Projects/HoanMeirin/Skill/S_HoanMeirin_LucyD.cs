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
	/// 工作间的小憩
	/// 选择一个效果触发：
	/// -使指向的目标获得沉睡，并优先抽取其的3个技能。
	/// -使指向的目标获得透露，恢复3点法力值，并优先抽取其的1个技能。
	/// 队伍中同时存在红美铃和小野塚小町时，可以同时选择并使其分别指向红美铃与小野塚小町。
	/// </summary>
    public class S_HoanMeirin_LucyD:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            List<Skill> SkillList = new List<Skill>()
            {
                Skill.TempSkill("S_HoanMeirin_LucyD_H", Targets[0], Targets[0].MyTeam),
                Skill.TempSkill("S_HoanMeirin_LucyD_K", Targets[0], Targets[0].MyTeam)
            };
            //bool flag = false;
            foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (aliveChar.Info.KeyData == "Komachi")
                {
                    SkillList.Add(Skill.TempSkill("S_HoanMeirin_LucyD_EX", Targets[0], Targets[0].MyTeam));
                    //flag = true;
                    break;
                }
            }
            //if (!flag)
            //{
            //    BattleSystem.instance.AllyTeam.Draw(2);
            //    return;
            //}
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(SkillList, Del, "", back: false, ManaView: false));
        }
        private void Del(SkillButton Mybutton)
        {
            BattleChar battleChar = Mybutton.Myskill.Master;
            //foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
            //{
            //    if (aliveChar.Info.KeyData == GDEItemKeys.Character_Momori)
            //    {
            //        battleChar = aliveChar;
            //        break;
            //    }
            //}
            //if (battleChar == null)
            //{
            //    return;
            //}
            if (Mybutton.Myskill.MySkill.KeyID == "S_HoanMeirin_LucyD_H")
            {
                battleChar.BuffAdd("B_HoanMeirin_P", battleChar);
                BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
                BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
                BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_HoanMeirin_LucyD_K")
            {
                battleChar.BuffAdd("B_HoanMeirin_Komachi", battleChar);
                BattleSystem.instance.AllyTeam.AP += 4;
                //BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_HoanMeirin_LucyD_EX")
            {
                foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (aliveChar.Info.KeyData == "Komachi")
                    {
                        aliveChar.BuffAdd("B_HoanMeirin_Komachi", aliveChar);
                        BattleSystem.instance.AllyTeam.AP += 4;
                        //flag = true;
                    }
                    else if (aliveChar.Info.KeyData == "HoanMeirin")
                    {
                        aliveChar.BuffAdd("B_HoanMeirin_P", aliveChar);
                        BattleSystem.instance.AllyTeam.CharacterDraw(aliveChar);
                        BattleSystem.instance.AllyTeam.CharacterDraw(aliveChar);
                        BattleSystem.instance.AllyTeam.CharacterDraw(aliveChar);
                    }
                }
                //BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
            }
        }
    }
}