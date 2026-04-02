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
	/// 无寿之梦
	/// 每当使用手中自己的技能时受到&a点痛苦伤害。
	/// &b受到&c点伤害后，解除该减益（当前已经受到&d点伤害）。
	/// </summary>
    public class B_Yuyuko_S_3:Buff, IP_SkillUseHand_Team
    {
        public bool MainTCheck()
        {
            if (this._MainT == null)
            {
                this._MainT = (this.Usestate_F.BuffReturn("B_Yuyuko_T_3", false) as B_Yuyuko_T_3);
            }
            return this._MainT != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainTCheck();
            this.OnePassive = true;
            if (this.BChar.Info.Ally && !this.Usestate_F.BuffFind("B_Yuyuko_T_3", true))
            {
                this.Usestate_F.BuffAdd("B_Yuyuko_T_3", this.BChar);
            }
        }
        public override string DescExtended()
        {
            if (MainTCheck() && this.Usestate_F?.BuffFind("B_Yuyuko_T_3", true) == true)
            {
                return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.atk * 0.6f) * base.StackNum).ToString()).
              Replace("&b", this.Usestate_F.Info.Name).
              Replace("&c", _MainT.dmg_Need.ToString()).
              Replace("&d", _MainT.dmg_Count.ToString());
            }
            else
            {
                return base.DescExtended().Replace("&a", ((int)(this.BChar.GetStat.atk * 0.6f) * base.StackNum).ToString()).
              Replace("&b", this.BChar.Info.Name).
              Replace("&c", ((int)(this.BChar.Info.get_stat.maxhp * 0.3f)).ToString()).
              Replace("&d", "0");
            }
        }
        public IEnumerator Damage()
        {
            MasterAudio.PlaySound("SE_AcidEffect", 1f, null, 0f, null, null, false, false);
            this.BChar.Damage(base.Usestate_L, (int)(base.Usestate_L.GetStat.atk * 0.6f) * base.StackNum, false, true, true, 0, false, false, false);
            yield return new WaitForSecondsRealtime(0.3f);
            yield break;
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.BasicSkill && skill.Master == this.BChar)
            {
                BattleSystem.DelayInputAfter(this.Damage());
            }
        }
        public B_Yuyuko_T_3 _MainT;
    }
}