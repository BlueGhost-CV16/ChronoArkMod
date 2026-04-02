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
using System.Threading;
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 中奖剑
    /// 在篝火处与英雄及以上品质的装备合成时升级为琪露诺的圣剑。
    /// 受到攻击后，获得1层“勇气”增益。
    /// <color=#919191>形似冰棒的双手巨剑，带来正义的制裁，想要再来一发吗？</color>
    /// </summary>
    public class Cirno_PopsicleStickSword : EquipBase, IP_Hit, IP_Dodge
    {
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar && SP.SkillData.IsDamage)
            {
                this.BChar.BuffAdd("B_Cirno_Explorer_0", this.BChar);
            }
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage)
            {
                this.BChar.BuffAdd("B_Cirno_Explorer_0", this.BChar);
            }
        }
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 2f;
            this.PlusStat.def = 15f;
            this.PlusStat.hit = 5f;
            this.PlusPerStat.MaxHP = 24;
            //this.PlusStat.maxhp = 24;
            this.PlusStat.AggroPer = 50;
        }
    }
}