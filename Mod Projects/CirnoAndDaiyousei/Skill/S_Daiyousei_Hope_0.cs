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
	/// 希望「灼热的希望之力」
	/// 使用时如果自身有“希望”增益，消耗1层并连锁治疗自己39%。
	/// 再起：本回合内，自身获得的“希望”增益层数不少于2层。
	/// </summary>
    public class S_Daiyousei_Hope_0: SkillExtended_Daiyousei, IP_TurnEndSunked
    {
        public override string DescExtended(string desc)
        {
            //string text;
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.reg * 0.39f)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.BuffFind("B_Daiyousei_Hope_0"))
            {
                this.BChar.BuffReturn("B_Daiyousei_Hope_0").SelfStackDestroy();
                this.BChar.Heal(this.BChar, this.BChar.GetStat.reg * 0.39f, this.BChar.GetCri(), false, new BattleChar.ChineHeal());
            }
        }
        public void TurnEndSunked()
        {
            //Debug.Log("回合结束！");
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HopeNum >= 2 && !this.MySkill.BasicSkill && !BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
            {
                //Debug.Log("发现牌库/弃牌库的此牌！");
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().Redraw_EndList.Add(this);
                //BattleSystem.DelayInput(Draw());
            }
        }
    }
}