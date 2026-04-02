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
using NLog.Filters;
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 种子萌发
    /// 回合开始时，优先抽取自己的一个治疗技能，然后解除该增益。
    /// </summary>
    public class B_Daiyousei_S_2 : Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            if (BattleSystem.instance != null)
            {
                Skill skill2 = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill skill) => skill.Master == this.BChar && skill.IsHeal);
                if (skill2 != null)
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill2);
                }
                else
                {
                    BattleSystem.instance.AllyTeam.Draw();
                }
                this.SelfDestroy();
            }
        }
    }
}