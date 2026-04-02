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
    /// 魔力
    /// 放逐牌库中的技能每被移除1张，获得1点魔力。
    /// 当前魔力：&a。
    /// </summary>
    public class B_Koakuma_P : Buff, IP_BuffObject_Updata_Koakuma
    {
        private int Magic_Power = 0;
        public void Magic_Power_Change(int num)
        {
            Magic_Power += num;
            if (Magic_Power < 0)
            {
                Magic_Power = 0;
            }
            foreach (IP_Magic_Change ip in this.BChar.IReturn<IP_Magic_Change>())
            {
                ip?.MagicChange(this, num);
            }
        }
        public bool Magic_Power_Check(int num)
        {
            return Magic_Power >= num;
        }
        public int Magic_Power_Count()
        {
            return Magic_Power;
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //this.Magic_Power = 0;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Magic_Power.ToString());
        }
        public void BuffObject_Updata(BuffObject obj)
        {
            obj.StackText.text = this.Magic_Power.ToString();
        }
    }
}