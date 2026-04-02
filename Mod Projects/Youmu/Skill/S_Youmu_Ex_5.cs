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
	/// 断迷剑「迷津慈航斩」
	/// 对除目标以外的敌人造成一半的伤害。
	/// </summary>
    public class S_Youmu_Ex_5 : S_Youmu_5
    {
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&b", (this.BChar.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Card.ToString()).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 110f)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&b", "3").Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 110f)).ToString());
        }
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_5" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(3, this.BChar);
            }
            return true;
        }
        public override void Init()
        {
            base.Init();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_5")
            //{
                //EX_ability_Youmu.SpellCardChange(this.buffCount_N, this.BChar);
                //this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                BattleSystem.DelayInput(Remove());
            //}
        }
        public IEnumerator Remove()
        {
            yield return null;
            //EX_ability_Youmu.SpellCardChange(this.buffCount_N, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, (this.BChar.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Card));
            //Debug.Log("符卡释放结束");
            //if (this.BChar.BuffFind("B_Youmu_SC", true))
            //{
            //    this.BChar.BuffRemove("B_Youmu_SC", true);
            //}
            yield break;
        }
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
        //}
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
            {
                if (BattleSystem.instance.EnemyTeam.AliveChars[i] != hit)
                {
                    BattleSystem.instance.EnemyTeam.AliveChars[i].Damage(BChar, (int)Misc.PerToNum(BChar.GetStat.atk, 110f), Cri: false);
                }
            }
            //if (this.BChar.BuffFind("B_Youmu_SC", true))
            //{
            //    this.BChar.BuffRemove("B_Youmu_SC", true);
            //}
        }
    }
}