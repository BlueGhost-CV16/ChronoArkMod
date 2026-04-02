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
namespace AkiSister
{
    /// <summary>
    /// 「金色传说」
    /// 该技能将造成痛苦伤害。
    /// 手中每个带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能都会增加该技能20%的伤害量。
    /// 使用后，为手中所有技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
    /// </summary>
    public class S_AkiMinoriko_Boss_6 : Skill_Extended_Aki, IP_ChangeDamageState
    {
        public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (SP.SkillData.MySkill.KeyID == this.MySkill.MySkill.KeyID)
            {
                ToPain = true;
            }
        }
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null )
            {
                int num = 0;
                List<Skill> list = new List<Skill>();
                list.AddRange(BattleSystem.instance.AllyTeam.Skills);
                foreach (Skill skill in list)
                {
                    if (EX_AkiMinoriko_P.PotatoCheck(skill))
                    {
                        num++;
                    }
                }
                this.PlusSkillPerFinal.Damage = 10 * num;
            }
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            BattleSystem.DelayInputAfter(this.Del());
        }
        public IEnumerator Del()
        {
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != this.MySkill)
                {
                    EX_AkiMinoriko_P.PotatoAdd(skill);
                    yield return new WaitForSecondsRealtime(0.1f);
                }
            }
            yield return null;
        }
    }
}