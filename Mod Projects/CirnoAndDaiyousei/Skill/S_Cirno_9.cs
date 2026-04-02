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
	/// 妖符「妖精的恶作剧！」
	/// 如果指向的目标是敌人，施加2层“发怒！”。
	/// 如果指向的目标是友军，施加1层“恶作剧！”。
	/// </summary>
    public class S_Cirno_9:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            foreach (BattleChar b in Targets)
            {
                if (b.Info.Ally && b != this.BChar)
                {
                    b.BuffAdd("B_Cirno_T_9", this.BChar);
                }
                else if (!b.Info.Ally)
                {
                    b.BuffAdd(GDEItemKeys.Buff_B_Taunt, this.BChar);
                    //b.BuffAdd(GDEItemKeys.Buff_B_Taunt, this.BChar);
                }
            }
        }
    }
}