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
namespace Mokou
{
	/// <summary>
	/// 神宝「蓬莱的玉枝　-梦色之乡-」
	/// 本阶段内，辉夜受到伤害降低。
	/// 辉夜会发出逐渐强大的攻击。
	/// </summary>
    public class B_Kaguya_S_5:Buff, IP_TurnEnd ,IP_PlayerTurn_1
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (this.BChar.BuffFind("B_Kaguya_S_4", true))
            {
                this.BChar.BuffRemove("B_Kaguya_S_4", true);
            }
            if (this.BChar.BuffFind("B_Kaguya_S_4_0", false)) 
            {
                this.BChar.BuffRemove("B_Kaguya_S_4_0", false);
            }
        }
        public void Turn1()
        {
            switch (turn_count)
            {
                case 1:
                    this.PlusStat.DMGTaken = -100f;
                    this.PlusStat.RES_DOT = 50f;
                    this.PlusStat.RES_CC = 50f;
                    this.PlusStat.RES_DEBUFF = 50f;
                    break;
                case 2:
                    this.PlusStat.DMGTaken = -80f;
                    this.PlusStat.RES_DOT = 40f;
                    this.PlusStat.RES_CC = 40f;
                    this.PlusStat.RES_DEBUFF = 40f;
                    break;
                case 3:
                    this.PlusStat.DMGTaken = -50f;
                    this.PlusStat.RES_DOT = 25f;
                    this.PlusStat.RES_CC = 25f;
                    this.PlusStat.RES_DEBUFF = 25f;
                    break;
                case 4:
                    this.PlusStat.DMGTaken = -10f;
                    this.PlusStat.RES_DOT = 5f;
                    this.PlusStat.RES_CC = 5f;
                    this.PlusStat.RES_DEBUFF = 5f;
                    break;
                default:
                    this.PlusStat.DMGTaken = -10f;
                    this.PlusStat.RES_DOT = 5f;
                    this.PlusStat.RES_CC = 5f;
                    this.PlusStat.RES_DEBUFF = 5f;
                    break;
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            switch (turn_count)
            {
                case 1:
                    this.PlusStat.DMGTaken = -100f;
                    this.PlusStat.RES_DOT = 50f;
                    this.PlusStat.RES_CC = 50f;
                    this.PlusStat.RES_DEBUFF = 50f;
                    break;
                case 2:
                    this.PlusStat.DMGTaken = -80f;
                    this.PlusStat.RES_DOT = 40f;
                    this.PlusStat.RES_CC = 40f;
                    this.PlusStat.RES_DEBUFF = 40f;
                    break;
                case 3:
                    this.PlusStat.DMGTaken = -50f;
                    this.PlusStat.RES_DOT = 25f;
                    this.PlusStat.RES_CC = 25f;
                    this.PlusStat.RES_DEBUFF = 25f;
                    break;
                case 4:
                    this.PlusStat.DMGTaken = -10f;
                    this.PlusStat.RES_DOT = 5f;
                    this.PlusStat.RES_CC = 5f;
                    this.PlusStat.RES_DEBUFF = 5f;
                    break;
                default:
                    this.PlusStat.DMGTaken = -10f;
                    this.PlusStat.RES_DOT = 5f;
                    this.PlusStat.RES_CC = 5f;
                    this.PlusStat.RES_DEBUFF = 5f;
                    break;
            }
        }
        public void TurnEnd()
        {
            turn_count += 1;
        }
        public int turn_count = 1;
    }
}