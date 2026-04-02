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
	/// 不懈探索-记录
	/// 不懈探索已经记录过的技能：&a
	/// </summary>
    public class B_Cirno_Explorer_R_3_Record:Buff
    {
        public override string DescExtended()
        {
            string text = null;
            if (BattleSystem.instance != null && Daiyousei_EX.Save_SkillName.Count > 0)
            {
                for (int i = 0; i < Daiyousei_EX.Save_SkillName.Count; i++)
                {
                    text += "\n" + Daiyousei_EX.Save_SkillName[i];
                }
            }
            return base.DescExtended().Replace("&a", text);
        }
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null && BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            Daiyousei_EX = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>();
        }
        BV_Daiyousei_EX Daiyousei_EX;
    }
}