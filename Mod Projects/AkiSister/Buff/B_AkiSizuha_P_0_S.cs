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
using BasicMethods;
using Debug = UnityEngine.Debug;
namespace AkiSister
{
    /// <summary>
    /// 零落成泥
    /// 回合结束时，该增益每有1层，将弃牌库底的1个技能移入牌库底。解除该增益。
    /// </summary>
    public class B_AkiSizuha_P_0_S : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.NoShowTimeNum_Tooltip = true;
        }
        public void TurnEnd()
        {
            BattleSystem.DelayInput(this.Del());
            this.SelfDestroy();
        }
        public IEnumerator Del()
        {
            int num = base.StackNum > BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count ? BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count : base.StackNum;
            for (int i = 0; i < num; i++)
            {
                yield return BasicMethods.CustomMethods.I_SkillBackToDeck(BattleSystem.instance.AllyTeam.Skills_UsedDeck[BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count - 1], canExceptBack: true);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            yield return null;
        }
    }
}