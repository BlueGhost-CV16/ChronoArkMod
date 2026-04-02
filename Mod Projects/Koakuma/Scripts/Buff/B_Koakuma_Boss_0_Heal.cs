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
    /// 以书护体
    /// 在&a个倒计时内，自身受到的所有伤害变为0并恢复相当于伤害量的生命值。
    /// </summary>
    public class B_Koakuma_Boss_0_Heal : Buff, IP_DamageTakeChange
    {
        private int InitActionNum;
        private int CountDown = 2;
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended().Replace("&a", CountDown.ToString());
            }
            return base.DescExtended().Replace("&a", "2");
        }
        public override void Init()
        {
            this.NoShowTimeNum_Tooltip = true;
            if (BattleSystem.instance != null)
            {
                InitActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;
                CountDown = 2;
            }
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 20 && BattleSystem.instance != null)
            {
                this.Fixed_count = 0;
                if (InitActionNum != BattleSystem.instance.AllyTeam.TurnActionNum)
                {
                    CountDown--;
                    InitActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;
                }
                if (CountDown == 0)
                {
                    SelfDestroy();
                }
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (!Preview)
            {
                BattleSystem.DelayInput(this.Del(Dmg));
            }
            return 0;
        }
        IEnumerator Del(int Dmg)
        {
            this.BChar.Heal(this.BChar, Dmg, false);
            yield break;
        }
    }
}