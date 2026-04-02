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
	/// 勇气之心
	/// 暂时获得被动[凝聚的勇气之力]。
	/// </summary>
    public class B_Cirno_Explorer_Tem : Buff, IP_DrawNumChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            OutNum = DrawNum;
        }
    }
}