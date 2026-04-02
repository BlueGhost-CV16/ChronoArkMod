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
    /// <summary>
    /// 幽灵
    /// 攻击时给予目标一层[死亡的边界]。
    /// 被击杀后优先抽取1个击杀者的技能。
    /// </summary>
    public class B_Yuyuko_Ghost : Buff, IP_DamageTakeFinalOnlyHP, IP_Dead, IP_SkillUse_User
    {
        public override void Init()
        {
            base.Init();
            Killer = null;
        }
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended().Replace("&a", ((int)(this.BChar.GetStat.maxhp * 0.34)).ToString());
            }
            return null;
        }
        public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        {
            if (User != this.BChar)
            {
                Killer = User;
            }
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            int num = (int)(this.BChar.GetStat.maxhp * 0.34);
            if (num >= this.BChar.HP)
            {
                num = this.BChar.HP;
            }
            this.BChar.Damage(this.BChar, num, false, true);
        }
        public void Dead()
        {
            BattleSystem.instance.AllyTeam.CharacterDraw(Killer, null);
        }
        private BattleChar Killer = null;
    }
}