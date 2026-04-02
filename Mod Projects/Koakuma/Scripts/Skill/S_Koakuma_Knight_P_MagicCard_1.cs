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
    public class S_Koakuma_Knight_P_MagicCard_1 : Skill_Extended, IP_SkillUseHand_Team, IP_SkillSelfExcept
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void HandInit()
        {
            base.HandInit();
            //this.Buffcheck();
        }
        //private void Buffcheck()
        //{
        //    int num = 1;
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //    {
        //        if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
        //        {
        //            num++;
        //        }
        //    }
        //    if (num != Lastnum)
        //    {
        //        Lastnum = num;
        //        this.TargetBuff.Clear();
        //        this.MySkill.MySkill.Effect_Target.Buffs.Clear();
        //        for (int i = 0; i < num; i++)
        //        {
        //            base.SkillBuffAdd(new GDEBuffData("B_Koakuma_Knight_P_MagicCard_1"), true, 0);
        //        }
        //    }
        //}
        public void SKillUseHand_Team(Skill skill)
        {
            //this.Buffcheck();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = 1;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                {
                    num++;
                }
            }
            if (num != Lastnum)
            {
                Lastnum = num;
                this.TargetBuff.Clear();
                this.MySkill.MySkill.Effect_Target.Buffs.Clear();
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
                {
                    for (int i = 0; i < num; i++)
                    {
                        battleChar.BuffAdd("B_Koakuma_Knight_P_MagicCard_1", this.BChar);
                    }
                }
            }
        }
        public bool SelfExcept(SkillLocation skillLoaction)
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                battleChar.BuffAdd("B_Koakuma_Knight_P_MagicCard_1", this.BChar);
                battleChar.BuffAdd("B_Koakuma_Knight_P_MagicCard_1", this.BChar);
            }
            return true;
        }
        private int Lastnum = 0;
    }
}