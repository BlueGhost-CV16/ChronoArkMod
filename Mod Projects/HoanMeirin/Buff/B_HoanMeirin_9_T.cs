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
    /// 张灯结彩
    /// 回合结束时，将弃牌库中随机一个自身的技能洗入牌库底。
    /// </summary>
    public class B_HoanMeirin_9_T : Buff//, IP_TurnEnd
    {
        //public void TurnEnd()
        //{
        //    List<Skill> skills = new List<Skill>();
        //    foreach (Skill skill in this.BChar.MyTeam.Skills_UsedDeck)
        //    {
        //        if (skill.Master == this.BChar)
        //        {
        //            skills.Add(skill);
        //        }
        //    }
        //    if (skills.Count > 0)
        //    {
        //        CustomMethods.I_SkillBackToDeck(skills.Random(this.BChar.GetRandomClass().Main));
        //    }
        //}
    }
}