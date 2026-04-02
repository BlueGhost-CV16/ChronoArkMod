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
using System.Security.Cryptography;
using System.Net;
namespace Koakuma
{
    /// <summary>
    /// 蓝宝石的存在证明
    /// 造成的治疗效果增加40%。
    /// </summary>
    public class B_Koakuma_P_2_1 : Buff, IP_HealChange, IP_TargetedAlly, IP_TurnEnd
    {
        public int HealCount = 0;
        public string Desc = "暗淡的";
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.AggroPer = -100 + HealCount * 10;
            this.Desc_Change();
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (HealCount >= 30)
            {
                this.PlusStat.dod = 15;
                this.PlusStat.DMGTaken = -20;
            }
            else if (HealCount >= 20)
            {
                this.PlusStat.dod= 10;
                this.PlusStat.DMGTaken = -10;
            }
            else if (HealCount >= 10)
            {
                this.PlusStat.DMGTaken = -10;
            }
            this.Desc_Change();
        }
        public override string DescExtended()
        {
            string des = base.DescExtended().Replace("&a", HealCount.ToString()).Replace("&c", Desc);
            if (HealCount >= 40)
            {
                des = des.Replace("&b", CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_4") + ((int)(this.BChar.GetStat.reg * 0.8)).ToString() +
                  CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_6"));
            }
            else if (HealCount >= 20)
            {
                des = des.Replace("&b", CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_4") + ((int)(this.BChar.GetStat.reg * 0.5)).ToString() +
                  CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_5"));
            }
            else
            {
                des = des.Replace("&b", "");
            }
            return des;
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (Healer == this.BChar)
            {
                if (HealCount < 40)
                {
                    HealCount += 4;
                }
                HealNum += (int)(HealNum * HealCount / 100);
            }
            this.Desc_Change();
            //switch (HealCount)
            //{
            //    case 0:
            //        Desc = "蓝宝石散发着暗淡的光芒。";
            //        break;
            //    case 10:
            //        Desc = "蓝宝石散发着微弱的光芒。";
            //        break;
            //    case 20:
            //        Desc = "蓝宝石散发着光芒。";
            //        break;
            //    case 30:
            //        Desc = "蓝宝石散发着暗淡的光芒。";
            //        break;
            //    case 40:
            //        Desc = "蓝宝石散发着璀璨的光芒。";
            //        break;
            //}
        }
        public string Desc_Change()
        {
            switch (HealCount)
            {
                case 0:
                    Desc = CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_0");
                    break;
                case 10:
                    Desc = CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_1");
                    break;
                case 20:
                    Desc = "";
                    break;
                case 30:
                    Desc = CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_2");
                    break;
                case 40:
                    Desc = CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_P_2_1_3");
                    break;
            }
            return Desc;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            foreach (BattleChar b in SaveTargets)
            {
                if (b.Info.Ally)
                {
                    if (HealCount >= 40)
                    {
                        b.Heal(this.BChar, 80, 0, 0);
                    }
                    else if (HealCount >= 20)
                    {
                        b.Heal(this.BChar, 50, 0, 0);
                    }
                }
            }
            yield break;
        }
        public void TurnEnd()
        {
            if (HealCount >= 40 && this.BChar.MagicPower_Change(-6))
            {
                foreach (StackBuff stackBuff in this.StackInfo)
                {
                    if (stackBuff.RemainTime != 0)
                    {
                        stackBuff.RemainTime++;
                    }
                }
            }
        }
    }
}