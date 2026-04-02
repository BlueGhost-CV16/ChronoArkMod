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
using PItem;
namespace Mokou
{
	/// <summary>
	/// 「永夜归返　-世间开明-」
	/// </summary>
    public class S_Kaguya_End_5 : Skill_Extended
    {
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            foreach (BattleChar b in Targets)
            {
                if (b.GetBuffs(BattleChar.GETBUFFTYPE.DOT, false, false) != null)
                {
                    foreach (Buff buff in b.GetBuffs(BattleChar.GETBUFFTYPE.DOT, false, false))
                    {
                        if (buff.BuffData.Key == "B_Mokou_T_1" || buff.BuffData.Key == "B_Kaguya_T_9" || buff.BuffData.Key == "B_Kaguya_T_10")
                        {
                            int num = 0;
                            num += buff.Tick();
                            num *= buff.StackInfo[0].RemainTime;
                            int count = buff.StackNum;
                            int num1 = num / count;
                            b.Damage(this.BChar, num1, false, true, false, 0, false, false, false);
                            buff.SelfDestroy();
                        }
                    }
                }
            }
        }
    }
}