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
namespace Koakuma
{
    /// <summary>
    /// 磷灰石的怠惰现象
    /// 无法行动，受到伤害后解除。
    /// 解除时，回复1点费用，优先抽取自身的1个技能，附带费用消耗减少1点。
    /// </summary>
    public class B_Koakuma_P_4_1 : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Stun = true;
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg > 0)
            {
                this.SelfDestroy();
            }
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            //BattleSystem.instance.AllyTeam.AP++;
            BattleSystem.instance.AllyTeam.CharacterDraw(this.BChar, Drawinput);
            BattleSystem.instance.AllyTeam.CharacterDraw(this.BChar, Drawinput);
        }
        public void Drawinput(Skill skill)
        {
            Skill_Extended skill_Extended = new Skill_Extended
            {
                APChange = -1
            };
            skill.ExtendedAdd(skill_Extended);
        }
    }
}