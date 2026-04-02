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
	/// 寿命「通向无寿国的期票」
	/// 累计受到&a（最大体力值的20%）点伤害后，取消该技能。
	/// 已受到伤害：&b
	/// </summary>
    public class S_Yuyuko_10:Skill_Extended
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_S_10", false) as B_Yuyuko_S_10);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
        }
        public override string DescExtended(string desc)
        {
            this.MainPCheck();
            return base.DescExtended(desc)?.Replace("&a", ((int)this.BChar.Info.get_stat.maxhp * 0.2).ToString()).
              Replace("&b", _MainP.damageTaken.ToString());
        }
        //public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        //{
        //    this.damageTaken += Dmg;
        //    if (this.damageTaken >= this.BChar.Info.get_stat.maxhp * 0.2)
        //    {
        //        BattleSystem.instance.ActWindow.CastingWaste(this.MySkill);
        //        BattleSystem.instance.EnemyCastSkills.RemoveAll((CastingSkill a) => a.skill.MySkill.KeyID == this.MySkill.MySkill.KeyID);
        //        //this.BChar.BuffReturn(ModItemKeys.Buff_Diana_P_2, false).StackInfo[0].RemainTime--;
        //    }
        //}
        //private int damageTaken = 0;
        public B_Yuyuko_S_10 _MainP;
    }
}