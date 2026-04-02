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
	/// 断命剑「冥想斩」
	/// 符卡：4——断迷剑「迷津慈航斩」
	/// 这张牌需要消耗2层符卡层数才能打出。
	/// </summary>
    public class S_Youmu_5:SkillExtended_Youmu, IP_SCUpdate
    {
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null && this.BChar.BuffFind("B_Youmu_P"))
            {
                return base.DescExtended(desc)?.Replace("&b", (this.BChar.BuffReturn("B_Youmu_P") as B_Youmu_P)?.Spell_Card.ToString());
            }
            return base.DescExtended(desc)?.Replace("&b", "0");
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //if (this.BChar.BuffFind("B_Youmu_P"))
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //}
        }
        public override void HandInit()
        {
            base.HandInit();
            this.OnePassive = true;
            if (this.BChar.BuffFind("B_Youmu_P"))
            {
                this?.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //if (this.MySkill.MySkill.KeyID == "S_Youmu_5")
            //{
            BattleSystem.DelayInput(this.UseSuperCard(this.BChar, (this.BChar.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Card));
                //EX_ability_Youmu.SpellCardChange(-this.buffCount_N, this.BChar);
                //this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
            //}
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            //if (this.MySkill.MySkill.KeyID == "S_Youmu_5")
            //{
            //    //for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
            //    //{
            //    //    if (BattleSystem.instance.EnemyTeam.AliveChars[i] != hit)
            //    //    {
            //    //        BattleSystem.instance.EnemyTeam.AliveChars[i].Damage(BChar, DMG / 2, Cri: false);
            //    //    }
            //    //}
            //    if (this.BChar.BuffFind("B_Youmu_SC", true))
            //    {
            //        this.BChar.BuffRemove("B_Youmu_SC", true);
            //    }
            //}
        }
        //public int buffCount_L = 0;
        //public int buffCount_N = 0;
        //public int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12)
        //    {
        //        this.Fixed_count = 0;
        //        this.buffCount_N = this.BChar.BuffReturn("B_Youmu_P")?.StackNum ?? 0;
        //        //if (buffCount_N != buffCount_L && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //        //{
        //        //    if (buffCount_N > buffCount_L)
        //        //    {
        //        //        this.APChange -= this.buffCount_N - this.buffCount_L;
        //        //    }
        //        //    else
        //        //    {
        //        //        this.APChange += this.buffCount_L - this.buffCount_N;
        //        //    }
        //        //}
        //        if (buffCount_N != buffCount_L && !this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //        {
        //            //Debug.Log("符卡层数:" + this.buffCount_N);
        //            foreach (string card in YoumuCard)
        //            {
        //                if (this.MySkill.MySkill.KeyID == card)
        //                {
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_5")
        //                    {
        //                        if (this.buffCount_N >= 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_5");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_5")
        //                    {
        //                        if (this.buffCount_N < 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_5");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    break;
        //                }
        //            }
        //        }
        //        if (this.BChar.BuffFind("B_Youmu_P"))
        //        {
        //            this.buffCount_L = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //        }
        //        else
        //        {
        //            this.buffCount_L = 0;
        //        }
        //        //Debug.Log("当前符卡为" + this.oldSkill);
        //    }
        //}
        //public override void FixedUpdate()
        //{
        //
        //}
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            //this.buffCount_N = (MainBuff as B_Youmu_P).Spell_Card;
            if (!this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
            {
                //Debug.Log("符卡层数:" + this.buffCount_N);
                if (YoumuCard.Contains<string>(this.MySkill.MySkill.KeyID))
                {
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_5" && (MainBuff as B_Youmu_P).Spell_Card >= 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_5");
                        BattleSystem.DelayInputAfter(this.Cost_Check());
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_5" && (MainBuff as B_Youmu_P).Spell_Card < 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_5");
                        BattleSystem.DelayInputAfter(this.Cost_Check());
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
        private IEnumerator Cost_Check()
        {
            yield return new WaitForFixedUpdate();
            if (this.BChar.BuffFind("B_Youmu_P"))
            {
                this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            }
            yield break;
        }
        //public override bool Terms()
        //{
        //    if (this.MySkill.MySkill.KeyID == "S_Youmu_5")
        //    {
        //        if (this.BChar.BuffFind("B_Youmu_P"))
        //        {
        //            if (this.BChar.BuffReturn("B_Youmu_P").StackNum >= 2)
        //            {
        //                return true;
        //            }
        //        }
        //        return false;
        //    }
        //    return true;
        //}
    }
}