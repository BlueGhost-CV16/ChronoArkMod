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
    /// 琪露诺
    /// Passive:
    /// 敌人出现时，对其施加一层冻伤debuff。
    /// 每次击中敌人，给予其1层冻伤debuff。
    /// 自身处于冻结状态时，更容易受到敌人攻击，并且受击时给予所有敌人1层冻伤。
    /// </summary>
    public class P_Cirno_Explorer : Passive_Char, IP_BattleStart_Ones, IP_DrawNumChange//, IP_LevelUp
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void BattleStart(BattleSystem Ins)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            //if ((CharacterSkinData.GetEnableSkinData("Cirno")?.Key) == "Cirno_Explorer")
            //{
            //    Cirno_Skin = true;
            //}
            //Battle_Start = true;
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            OutNum = DrawNum;
        }
        //public void LevelUp()
        //{
        //    if (!Skin_Check)
        //    {
        //        if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>() == null)
        //        {
        //            PlayData.TSavedata.AddCustomValue(new DaiyouseiSkinCustomValue());
        //        }
        //        if ((CharacterSkinData.GetEnableSkinData("Cirno")?.Key) == "Cirno_Explorer")
        //        {
        //            Cirno_Skin = true;
        //            PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>().CirnoSkin = true;
        //        }
        //        this.Skin_Check = true;
        //    }
        //}
        //private bool Skin_Check = false;
    }
}