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
    /// 恶作剧！
    /// 回合结束时，对&a使用一张普通攻击。
    /// </summary>
    public class B_Cirno_T_9 : Buff, IP_TurnEnd, IP_TurnEndButtonEnemy
    {
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Usestate_F.Info.Name);
        }
        public void TurnEnd()
        {
            //if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 1 && !this.Usestate_F.IsDead)
            //{
            //    BattleSystem.DelayInput(AllyAttack());
            //}
            //else
            //{
            //    SelfDestroy();
            //}
        }
        public IEnumerator AllyAttack()
        {
            //List<BattleAlly> list = new List<BattleAlly>();
            //foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
            //{
            //    if (aliveChar )
            //    {
            //        list.Add(aliveChar as BattleAlly);
            //    }
            //}
            if (!this.Usestate_F.IsDead)
            {
                Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_PharosHighPriest_1_0, BChar, BChar.MyTeam);
                skill.FreeUse = true;
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, this.Usestate_F, UseButton: false, Debuff: true, Quick: false));
            }
            SelfDestroy();
        }

        public void TurnEndButtonEnemy()
        {
            if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 1 && !this.Usestate_F.IsDead)
            {
                BattleSystem.DelayInput(AllyAttack());
            }
            else
            {
                SelfDestroy();
            }
        }
    }
}