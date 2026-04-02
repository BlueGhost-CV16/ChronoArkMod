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
    /// 大酱的照料
    /// 受到来自&a的治疗时，如果自身体力值未满，消耗1层此增益使治疗量增加&b（&a的39%治疗力）点。
    /// </summary>
    public class B_Daiyousei_0 : Buff, IP_HealChange
    {
        public override string DescExtended()
        {
            if (base.Usestate_L != null)
            {
                return base.DescExtended().Replace("&a", base.Usestate_L.Info.Name).Replace("&b", ((int)(base.Usestate_L.Info.get_stat.reg * 0.39f)).ToString());
            }
            else
            {
                return base.DescExtended().Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.39f)).ToString());
            }
        }
        public override void Init()
        {
            base.Init();
            this.PlusStat.dod = 8f;
            if (BattleSystem.instance != null && BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if ((Healer == this.Usestate_F || Healer == this.Usestate_L) && HealedChar == this.BChar && HealNum >= 0 && this.BChar.HP < this.BChar.Info.get_stat.maxhp)
            {
                HealNum += (int)(this.Usestate_L.Info.get_stat.reg * 0.39f);
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedNum += 1;
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().CharAdd(this.BChar);
                this.SelfStackDestroy();
                //foreach (IP_CareCost ip in BattleSystem.instance.IReturn<IP_CareCost>())
                //{
                //    try
                //    {
                //        ip?.CareCost(this.BChar);
                //    }
                //    catch
                //    {
                //    }
                //}
            }
        }
    }
}