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
namespace Koakuma
{
    /// <summary>
    /// 「蓝宝石的存在证明」
    /// 使用后，随机解除目标的2个减益。
    /// </summary>
    public class S_Koakuma_P_2_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in Targets)
            {
                List<Buff> buffs = BattleChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true);
                for (int i = 0; i < 2; i++)
                {
                    if (buffs.Count >= 1)
                    {
                        Buff buff = buffs.Random(this.BChar.GetRandomClass().Main);
                        buffs.Remove(buff);
                        buff.SelfDestroy();
                    }
                }
            }
        }
    }
}