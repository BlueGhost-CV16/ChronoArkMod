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
using Spine;
namespace Koakuma
{
    /// <summary>
    /// 魔符「月下的舞踏」
    /// 如果指向的其它友军拥有体力极限，同样给予[绯红的月夜]增益。
    /// 解读：魔力1：再次阅读一次。
    /// </summary>
    public class S_Koakuma_4_0 : Skill_Extended_Koakuma
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in Targets)
            {
                if (BattleChar.HP < BattleChar.Recovery && BattleChar != this.BChar)
                {
                    BattleSystem.DelayInput(Del(BattleChar));
                }
            }
        }
        IEnumerator Del(BattleChar MainChar)
        {
            MainChar.BuffAdd("B_Koakuma_4_0", this.BChar);
            yield return new WaitForFixedUpdate();
        }
        public override void KoakumaReaded()
        {
            base.KoakumaReaded();
            if (this.BChar.MagicPower_Change(-1))
            {
                CustomMethods.Read_Again();
                //BattleSystem.DelayInputAfter(CustomMethods.Read_Again());
            }
        }
    }
}