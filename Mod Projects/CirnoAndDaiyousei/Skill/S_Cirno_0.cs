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
	/// 急冻冷冻法
	/// 如果指向的目标拥有的冻伤层数不大于1层，不会施加‘发怒’。
	/// </summary>
    public class S_Cirno_0:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //MySkill.MySkill.Effect_Target.Buffs.Clear();
            //this.TargetBuff.Clear();
            foreach (BattleChar b in Targets)
            {
                if (b.BuffFind("B_Cirno_0") && b.BuffReturn("B_Cirno_0").StackNum > 1)
                {
                    b.BuffAdd(GDEItemKeys.Buff_B_Taunt, this.BChar, PlusTagPer: 20);
                    //b.BuffAdd("B_Cirno_0", this.BChar);
                }
                //else
                //{
                //    b.BuffAdd("B_Cirno_0", this.BChar);
                //}
            }
        }
    }
}