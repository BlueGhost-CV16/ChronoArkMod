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
	/// 「Frost Columns」
	/// 所有友方被攻击前，如果攻击者是敌方，给予其1层冻伤与80%攻击力的伤害。如果攻击者的冻伤层数不大于2层，改为给予其2层冻伤与120%攻击力的伤害。
	/// </summary>
    public class B_Cirno_S_R_1:Buff, IP_TargetedAlly
    {
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString()).Replace("&b", ((int)(BChar.GetStat.atk * 0.8f)).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            if (Attacker.BuffReturn("B_Cirno_0")?.StackNum >= 3)
            {
                foreach (BattleChar SaveTarget in SaveTargets)
                {
                    if (SaveTarget.Info.Ally)
                    {
                        Skill skill2 = Skill.TempSkill("S_Cirno_R_1_0", this.BChar, this.BChar.MyTeam);
                        skill2.PlusHit = true;
                        skill2.FreeUse = true;
                        BChar.ParticleOut(skill2, Attacker);
                        yield return new WaitForSecondsRealtime(0.2f);
                        break;
                    }
                }
            }
            else
            {
                foreach (BattleChar SaveTarget in SaveTargets)
                {
                    if (SaveTarget.Info.Ally)
                    {
                        Skill skill2 = Skill.TempSkill("S_Cirno_R_1_1", this.BChar, this.BChar.MyTeam);
                        skill2.PlusHit = true;
                        skill2.FreeUse = true;
                        BChar.ParticleOut(skill2, Attacker);
                        yield return new WaitForSecondsRealtime(0.2f);
                        break;
                    }
                }
            }
        }
    }
}