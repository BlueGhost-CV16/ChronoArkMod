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
    /// 引诱死亡
    /// 每回合结束时，对所有角色施加1层[死亡的边界]。
    /// 如果那个角色有剩余的体力极限，多施加1层[死亡的边界]。
    /// 每有6只幽灵死亡，释放一次樱符「西行樱吹雪」。
    /// </summary>
    public class B_Yuyuko_P_0 : Buff, IP_TurnEnd, IP_SomeOneDead
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", _MainP.Ghost_DeadNum.ToString());
        }
        public void TurnEnd()
        {
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly != null)
                {
                    battleAlly.BuffAdd("B_Yuyuko_T", this.BChar);
                    if (battleAlly.HP < battleAlly.Recovery)
                    {
                        battleAlly.BuffAdd("B_Yuyuko_T", this.BChar);
                    }
                }
            }
        }
        public void SomeOneDead(BattleChar DeadChar)
        {
            //new WaitForSecondsRealtime(0.5f);
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                if (_MainP.Ghost_DeadNum >= 3)
                {
                    BattleSystem.DelayInput(this.Del());
                    _MainP.Ghost_DeadNum = 0;
                }
            }
            else
            {
                if (_MainP.Ghost_DeadNum >= 4)
                {
                    BattleSystem.DelayInput(this.Del());
                    _MainP.Ghost_DeadNum = 0;
                }
            }
        }
        private IEnumerator Del()
        {
            List<BattleChar> list = new List<BattleChar>();
            Skill skill = Skill.TempSkill("S_Yuyuko_5", this.BChar, this.BChar.MyTeam);
            list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
            BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
            yield break;
        }
        public B_Yuyuko_P _MainP;
    }
}