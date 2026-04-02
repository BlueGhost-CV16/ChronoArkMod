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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 寒符「Lingering Cold」
	/// 优先指向拥有最多[寒气]减益的目标。
	/// 延长目标所有减益1回合。
	/// </summary>
    public class S_LettyWhiterock_5 : Skill_Extended, IP_TargetAI
    {
        public bool MainCharCheck()
        {
            if (this.MainChar == null)
            {
                this.MainChar = BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main);
            }
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackNum > MainChar.BuffReturn("B_LettyWhiterock_T_0")?.StackNum)
                {
                    this.MainChar = battleChar;
                }
            }
            return this.MainChar != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainCharCheck();
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            foreach (BattleEnemy battleEnemy in Targets)
            {
                foreach (Buff buff in battleEnemy.GetBuffs(BattleChar.GETBUFFTYPE.DOT, false))
                {
                    foreach (StackBuff stackBuff in buff.StackInfo)
                    {
                        if (stackBuff.RemainTime != 0)
                        {
                            stackBuff.RemainTime++;
                        }
                    }
                }
                foreach (Buff buff2 in battleEnemy.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, false))
                {
                    foreach (StackBuff stackBuff2 in buff2.StackInfo)
                    {
                        if (stackBuff2.RemainTime != 0)
                        {
                            stackBuff2.RemainTime++;
                        }
                    }
                }
                foreach (Buff buff2 in battleEnemy.GetBuffs(BattleChar.GETBUFFTYPE.CC, false))
                {
                    foreach (StackBuff stackBuff2 in buff2.StackInfo)
                    {
                        if (stackBuff2.RemainTime != 0)
                        {
                            stackBuff2.RemainTime++;
                        }
                    }
                }
            }
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            if (this.MainCharCheck() && this.MainChar != null)
            {
                list.Add(this.MainChar);
            }
            return list;
        }
        public void TargetAIPreview(BattleEnemy MyBchar)
        {
            if (this.MainCharCheck() && this.MainChar != null)
            {
                TargetSelects.OneTarget(this.MainChar);
            }
        }
        public BattleChar MainChar = null;
    }
}