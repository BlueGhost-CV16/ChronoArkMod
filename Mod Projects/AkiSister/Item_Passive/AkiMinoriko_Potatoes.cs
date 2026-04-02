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
namespace AkiSister
{
    /// <summary>
    /// 飘香的番薯
    /// 每回合第一次交换技能时，根据其的拥有者，将一张拥有者相同的「收实者的梨樱草」置入手中。
    /// </summary>
    public class AkiMinoriko_Potatoes : PassiveItemBase, IP_PlayerTurn, IP_Discard
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Turn()
        {
            this.Used = false;
        }
        public void Discard(bool Click, Skill skill, bool HandFullWaste)
        {
            if (!this.Used && Click)
            {
                base.ShinyEffect();
                EX_AkiMinoriko_P.FlowerAdd(skill.Master);
                this.Used = true;
            }
        }
        public bool Used = false;
    }
}