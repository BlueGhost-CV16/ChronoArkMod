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
namespace Youmu
{
    public class SE_Youmu_5 : Skill_Extended, IP_SCUpdate
    {
        //private bool init = false;
        public override void Init()
        {
            base.Init();
            //if (this.BChar.BuffFind("B_Youmu_P") && !init)
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //    this.init = true;
            //}
        }
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    this.init = false;
        //}
        public override void HandInit()
        {
            base.HandInit();
            if (this.BChar.BuffFind("B_Youmu_P"))
            {
                this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            }
        }
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            this.APChange = -(MainBuff as B_Youmu_P).Spell_Card;
            //this.APChange = (this.BChar.BuffReturn("B_Youmu_P")?.StackNum) != null ? this.BChar.BuffReturn("B_Youmu_P").StackNum : 0;
        }
    }
}