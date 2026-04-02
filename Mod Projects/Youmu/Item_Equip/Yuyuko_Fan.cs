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
	/// 西行妖之殇
	/// 最大生命值-50%
	/// 攻击力+12%
	/// 命中率+20%
	/// 回避率+20%
	/// 弱化成功率+40%
	/// 造成非痛苦伤害时，给予敌人最大生命值-3%的弱化减益。
	/// </summary>
    public class Yuyuko_Fan:EquipBase, IP_DealDamage
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP = -50;
            this.PlusPerStat.Damage = 20;
            this.PlusStat.hit = 20f;
            this.PlusStat.cri = 20f;
            this.PlusStat.dod = 20f;
            this.PlusStat.HIT_DEBUFF = 20f;
        }
        public void DealDamage(BattleChar battleChar, int dmg, bool cri, bool dot)
        {
            if (!dot && !BattleSystem.instance.AllyTeam.AliveChars.Contains(battleChar))
            {
                battleChar.BuffAdd("B_Yuyuko_Fan", this.BChar, false, 150);
            }
        }
    }
}