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
    public class SkillEn_S_Mokou_R_3:Skill_Extended
    {
        private int checkCount = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                //this.APChange = -this.UseNum;
                //if (this.BChar.BuffFind("B_Kaguya_MokouMode"))
                //{
                //    if (BattleSystem.instance != null && this.BChar.BuffFind("B_Kaguya_MokouMode", false))
                //    {
                //        num = 4;
                //    }
                //    else
                //    {
                //        num = (this.BChar.Info.LV + 1) / 2;
                //    }
                //}
                if (this.BChar.BuffFind("B_Mokou_0", false))
                {
                    this.APChange = - this.BChar.BuffReturn("B_Mokou_0", false).StackNum;
                }
                else
                {
                    this.APChange = 0;
                }
            }
        }
    }
}