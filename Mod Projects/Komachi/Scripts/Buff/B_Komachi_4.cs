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
namespace Komachi
{
    /// <summary>
    /// 无间
    /// 回合结束时解除。
    /// 该角色行动后，给予该减益无法行动效果。（如果该减益导致该敌人跳过了行动，解除后获得6层干扰抗性）
    /// </summary>
    public class B_Komachi_4 : Buff, IP_WakeStun, IP_TurnEnd, IP_SkillUse_User_After
    {
        bool Stun = false;
        bool Wakestun = false;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (this.BE != null)
            {
                this.BE.gameObject.SetActive(Stun);
            }
        }
        public override string DescExtended()
        {
            string stun = "";
            if (Stun)
            {
                stun = CustomMethods.Komachi_Localization("Stun");
            }
            return base.DescExtended().Replace("&stun", stun);
        }
        public void SkillUseAfter(Skill SkillD)
        {
             this.PlusStat.Stun = true;
            Stun = true;
            this.BE.gameObject.SetActive(Stun);
        }
        //public override void BuffStat()
        //{
        //    base.BuffStat();
        //    if (Stun)
        //    {
        //        this.PlusStat.Stun = true;
        //    }
        //    Stun = true;
        //    if (this.BE != null)
        //    {
        //        this.BE.enabled = Stun;
        //    }
        //}
        public void WakeStun()
        {
            this.Wakestun = true;
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (Wakestun)
            {
                for (int i = 0; i < 6; i++)
                {
                    this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                }
            }
        }
        public void TurnEnd()
        {
            this.SelfDestroy();
        }
    }
}