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
using NLog.Targets;
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 疗愈「冰冻疗法」
	/// 释放时，同时向目标右边的角色释放。
	/// 如果目标拥有痛苦减益，则解除其痛苦减益，并于2回合内获得保护体力极限。
	/// </summary>
    public class S_Cirno_6:Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Daiyousei_EX"))
            {
                //Debug.Log("添加露西隐藏buff");
                BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Daiyousei_EX", BChar);
            }
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(this.Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            BattleSystem.DelayInput(new WaitForSecondsRealtime(0.1f));
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].Info.Ally)
            {
                if (BattleSystem.instance.AllyList.Count == 1)
                {
                    return;
                }
                int num = 0;
                for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
                {
                    if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
                    {
                        num = i;
                    }
                }
                List<BattleAlly> allyList = BattleSystem.instance.AllyList;
                List<BattleChar> list = new List<BattleChar>();
                if (allyList.Count > num + 1)
                {
                    list.Add(allyList[num + 1]);
                }
                else
                {
                    list.Add(allyList[0]);
                }
                if (list.Count != 0)
                {
                    Targets.AddRange(list);
                }
            }
            else if (BattleSystem.instance.EnemyList.Count != 1)
            {
                int Mynum = 0;
                List<BattleEnemy> list2 = (Targets[0] as BattleEnemy).EnemyPosNum(out Mynum);
                List<BattleChar> list3 = new List<BattleChar>();
                if (list2.Count > Mynum + 1)
                {
                    list3.Add(list2[Mynum + 1]);
                }
                else
                {
                    list3.Add(list2[0]);
                }
                if (list3.Count != 0)
                {
                    Targets.AddRange(list3);
                }
            }
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            for (int i = 0; i < Targets.Count; i++)
            {
                List<Buff> buffs = Targets[i].GetBuffs(BattleChar.GETBUFFTYPE.DOT, true, false);
                if (buffs.Count >= 1)
                {
                    buffs.Random(this.BChar.GetRandomClass().Main).SelfDestroy(false);
                    //Targets[i].BuffAdd("B_Cirno_S_6", this.BChar);
                }
            }
        }
        private void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
            Skill skill = Mybutton.Myskill.CloneSkill(true, Mybutton.Myskill.Master);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_Cirno_Explorer_R_3_0"))
                {
                    skill._AP = 0;
                }
            }
            BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, skill);
            if (!Mybutton.Myskill.Master.IsLucyNoC)
            {
                Mybutton.Myskill.Master.BuffAdd("B_Cirno_S_6", this.BChar);
            }
            new WaitForSecondsRealtime(0.1f);
        }
    }
}