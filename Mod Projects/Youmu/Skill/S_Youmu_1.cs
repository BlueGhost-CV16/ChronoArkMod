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
	/// 凭依之缚
	/// 使自己在本回合内无视嘲讽。
	/// </summary>
    public class S_Youmu_1:Skill_Extended
    {
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            if (hit.IsDead)
            {
                BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_1_0_S, BChar);
                return;
            }
            List<Skill> list = new List<Skill>
            {
                Skill.TempSkill("S_Youmu_1_0", BChar, BChar.MyTeam),
                Skill.TempSkill("S_Youmu_1_1", BChar, BChar.MyTeam)
            };
            foreach (Skill item in list)
            {
                item.DelObj = hit;
            }
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, "", back: false, ManaView: false));
        }

        private void Del(SkillButton Mybutton)
        {
            if (Mybutton.Myskill.MySkill.KeyID == "S_Youmu_1_0")
            {
                if (Mybutton.Myskill.DelObj != null)
                {
                    ((BattleChar)Mybutton.Myskill.DelObj).BuffAdd(GDEItemKeys.Buff_B_Priest_3_T_0, BChar);
                }
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_Youmu_1_1")
            {
                BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_1_0_S, BChar);
            }
        }
    }
}