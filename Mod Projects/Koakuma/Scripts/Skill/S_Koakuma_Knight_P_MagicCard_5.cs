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
using BasicMethods;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_MagicCard_5 : Skill_Extended, IP_SkillSelfExcept
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.atk * 0.3)).ToString());
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 12)
            {
                Fixed_count = 0;
                int num = 0;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                    {
                        num++;
                    }
                }
                if (num > 0)
                {
                    this.SkillBasePlusPreview.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.3 * num);
                }
                else
                {
                    this.SkillBasePlusPreview.Target_BaseDMG = 0;
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                {
                    num++;
                }
            }
            if (num > 0)
            {
                this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.3 * num);
            }
            else
            {
                this.SkillBasePlus.Target_BaseDMG = 0;
            }
        }
        public bool SelfExcept(SkillLocation skillLoaction)
        {
            BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(this.BChar, this.MySkill, false, true, false));
            if (!this.MySkill.IsEthereal())
            {
                BattleSystem.DelayInput(this.Draw());
            }
            return true;
        }
        public IEnumerator Draw()
        {
            Skill targetskill = BV_ExceptDeck.TryGetExcptedSkills().Find((Skill a) => a.CharinfoSkilldata == this.MySkill.CharinfoSkilldata);
            if (targetskill != null && !this.MySkill.Master.IsDead)
            {
                BV_ExceptDeck.RemoveSkill(targetskill);
                BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(this.MySkill);
            }
            yield return null;
            yield break;
        }
    }
}