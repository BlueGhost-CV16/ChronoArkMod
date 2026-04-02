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
    /// 流离飞散的魂灵
    /// 受击后，治疗攻击者（30%攻击力）点体力值并解除。
    /// 解除时，每层受到（30%攻击力）点痛苦伤害。
    /// </summary>
    public class B_Komachi_6 : Buff, IP_Hit
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(this.Usestate_F.GetStat.atk * 0.3)).ToString());
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg > 0 && SP.SkillData.Master.Info.Ally)
            {
                SP.SkillData.Master.Heal(this.Usestate_F, (float)(this.Usestate_F.GetStat.atk * 0.3), false);
                this.SelfStackDestroy();
            }
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            this.BChar.Damage(this.Usestate_F, (int)(this.Usestate_F.GetStat.atk * 0.3), false, true);
        }
    }
}