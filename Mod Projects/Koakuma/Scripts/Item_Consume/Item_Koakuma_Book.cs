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
namespace Koakuma
{
	/// <summary>
	/// 普普通通的魔法书
	/// 使用后，立刻遭遇一场极其艰难的战斗。
	/// </summary>
    public class Item_Koakuma_Book : UseitemBase
    {
        public override bool Use()
        {
            //if (PlayData.TSavedata.NowStageMapKey != "MasterMap")
            //{
            //    return false;
            //}
            CV_Koakuma_Boss fairyGameData = CustomMethods.GetFairyGameData();
            fairyGameData.replace = true;
            this.GetItem();
            return true;
        }
        public void GetItem()
        {
            InventoryManager.Reward(new List<ItemBase>
            {
                ItemBase.GetItem("Item_Koakuma_Apatite")
            });
        }
    }
}