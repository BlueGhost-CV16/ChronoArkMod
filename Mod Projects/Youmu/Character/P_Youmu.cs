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
using Spine;
namespace Youmu
{
	/// <summary>
	/// 魂魄妖梦
	/// Passive:
	/// 自身每使用两张牌，半灵会对随机目标进行一次弹幕射击。
	/// 自身每次使用技能时或者受到伤害时叠加一层符卡能量，符卡能量叠加至3层时获得1层符卡层数，部分卡牌可以消耗符卡层数进行强化。
	/// </summary>
    public class P_Youmu:Passive_Char, IP_EnemyAwake, IP_SkillUseHand_Team, IP_BattleStart_UIOnBefore, IP_DamageTake//, IP_BuffAddAfter, IP_SkillUse_User
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //this.PlusStat.PlusFixedMPUse = -1;
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (this.BChar.BuffFind("B_Youmu_P"))
            {
                (this.BChar?.BuffReturn("B_Youmu_P") as B_Youmu_P)?.Spell_Energy_Change(1);
            }
            //BattleSystem.DelayInput(Spell_Energy_Change(1));
        }
        //private IEnumerator Spell_Energy_Change(int num)
        //{
        //    if (this.BChar.BuffFind("B_Youmu_P"))
        //    {
        //        (this.BChar.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Energy_Change(num);
        //    }
        //    yield break;
        //}
        //public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        //{
        //    this.BChar.BuffAdd("B_Youmu_P_0", this.BChar);
        //}
        //public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        //{
        //    this.BChar.BuffAdd("B_Youmu_P_0", this.BChar);
        //}
        public void EnemyAwake(BattleChar Enemy)
        {
            Enemy.BuffAdd("B_Youmu_P_T", this.BChar);
        }
        //public void BattleStart(BattleSystem Ins)
        //{
        //    
        //}
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            this.skillCount = 0;
            this.BChar.BuffAdd("B_Youmu_P", this.BChar);
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                if(this.skillCount >= 1)
                {
                    BattleSystem.DelayInputAfter(this.Ienum());
                    this.skillCount = 0;
                }
                else
                {
                    skillCount++;
                }
            }
        }
        public IEnumerator Ienum()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            Skill halfsoul = Skill.TempSkill("S_Youmu_P", this.BChar, this.BChar.MyTeam);
            //halfsoul.isExcept = true;
            halfsoul.PlusHit = true;
            halfsoul.FreeUse = true;
            List<BattleChar> SaveTarget = new List<BattleChar>();
            //foreach (BattleChar bc in BattleSystem.instance.AllyTeam.AliveChars)
            //{
            //    if (bc.BuffFind("B_Youmu_1"))
            //    {
            //        SaveTarget.Add(bc);
            //    }
            //}
            foreach (BattleChar bc in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (bc.BuffFind("B_Youmu_1"))
                {
                    SaveTarget.Add(bc);
                }
            }
            if (SaveTarget.Count == 0)
            {
                this.BChar.ParticleOut(halfsoul, this.BChar.BattleInfo.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            else
            {
                this.BChar.ParticleOut(halfsoul, SaveTarget.Random(this.BChar.GetRandomClass().Main));
            }
            BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
            BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
            yield return new WaitForSecondsRealtime(0.2f);
            yield break;
        }
        //public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff MainBuff, StackBuff stackBuff)
        //{
        //    if (BuffTaker == this.BChar && MainBuff.BuffData.Key == "B_Youmu_P")
        //    {
        //        foreach (IP_SCUpdate ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUpdate>())
        //        {
        //            //Debug.Log("发现接口！");
        //            ip?.SCUpdate(BuffTaker, MainBuff);
        //        }
        //    }
        //}
        public int skillCount = 0;
        //private BattleChar SaveTarget = null;
    }
}