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
    /// 折伏无间
    /// 无视防御。
    /// </summary>
    public class S_Youmu_6 : SkillExtended_Youmu
    {
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
        public override bool Terms()
        {
            if (BattleSystem.instance != null && !this.MySkill.isExcept)
            {
                return EX_ability_Youmu.CheckCard(1, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            TargetBuff.Clear();
            if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).Boss)
            {
                BuffTag buffTag = new BuffTag
                {
                    User = BChar,
                    PlusTagPer = 0,
                    BuffData = new GDEBuffData("B_Youmu_Limit_Boss")
                };
                TargetBuff.Add(buffTag);
            }
            else
            {
                BuffTag buffTag2 = new BuffTag
                {
                    User = BChar,
                    PlusTagPer = 20,
                    BuffData = new GDEBuffData("B_Youmu_Limit")
                };
                TargetBuff.Add(buffTag2);
            }
            BattleSystem.DelayInputAfter(Remove());
        }
        public IEnumerator Remove()
        {
            yield return null;
            if (!this.MySkill.isExcept)
            {
                //Debug.Log("消耗符卡层数");
                //this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                //EX_ability_Youmu.SpellCardChange(2, this.BChar);
                BattleSystem.DelayInput(UseSuperCard(this.BChar, 1));
            }
            //Debug.Log("符卡释放结束");
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
            yield break;
        }
    }
}