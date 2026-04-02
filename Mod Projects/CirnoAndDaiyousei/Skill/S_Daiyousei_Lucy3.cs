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
	/// 妖精的闲暇时光
	/// 随机展示弃牌库中的3个技能（不包括稀有技能），可以从中选择1个技能，将其置于牌库底。
	/// 随后，抽取2个技能。
	/// </summary>
    public class S_Daiyousei_Lucy3:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CustomMethods.SunkedSkill(this.BChar, Target: Targets[0]);
            //List<Skill> list = new List<Skill>();
            //List<Skill> list2 = new List<Skill>();
            //foreach (Skill skill in this.BChar.MyTeam.Skills_UsedDeck)
            //{
            //    if (!skill.MySkill.Rare)
            //    {
            //        list.Add(skill);
            //    }
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    if (list.Count != 0)
            //    {
            //        Skill item = list.Random(this.BChar.GetRandomClass().Main);
            //        list.Remove(item);
            //        list2.Add(item);
            //    }
            //}
            //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, new SkillButton.SkillClickDel(this.Del), "请选择置入牌库底的技能", true));
            BattleSystem.DelayInputAfter(this.Draw());
        }
        //private void Del(SkillButton Mybutton)
        //{
        //    BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Mybutton.Myskill));
        //}
        private IEnumerator Draw()
        {
            yield return null;
            this.MySkill.Master.MyTeam.Draw(2);
            yield break;
        }
    }
}