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
using UnityEngine.Experimental.PlayerLoop;
namespace Youmu
{
    /// <summary>
    /// 蝴蝶梦之舞
    /// </summary>
    public class B_Yuyuko_S_2 : Buff//, IP_WakeStun
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                this.PlusStat.DMGTaken = -50f;
                //this.PlusStat.def = 50f;
                this.PlusStat.dod = 50f;
                this.PlusStat.RES_CC = 80f;
                this.PlusStat.RES_DEBUFF = 80f;
                this.PlusStat.RES_DOT = 80f;
            }
            else
            {
                this.PlusStat.DMGTaken = -20f;
                //this.PlusStat.def = 20f;
                this.PlusStat.dod = 20f;
                this.PlusStat.RES_CC = 50f;
                this.PlusStat.RES_DEBUFF = 50f;
                this.PlusStat.RES_DOT = 50f;
            }
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            foreach (CastingSkill castingSkill in BattleSystem.instance.EnemyCastSkills)
            {
                if (castingSkill.skill.MySkill.KeyID == "S_Yuyuko_2" && castingSkill.CastSpeed != 0)
                {
                    return;
                }
            }
            foreach (CastingSkill castingSkill in BattleSystem.instance.SaveSkill)
            {
                if (castingSkill.skill.MySkill.KeyID == "S_Yuyuko_2" && castingSkill.CastSpeed != 0)
                {
                    return;
                }
            }
            this.SelfDestroy();
        }
        public B_Yuyuko_P _MainP;
    }
}