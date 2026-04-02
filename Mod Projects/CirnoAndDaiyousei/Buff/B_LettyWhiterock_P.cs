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
    /// 永霜之躯
    /// 受到攻击时，向攻击者施加1层[寒气]。
    /// 受到伤害时，如果伤害来源拥有[寒气]减益，受到的伤害降低9%*其的[寒气]层数。
    /// <Hard>每损失150的体力值，向所有调查员施加3层[寒气]。
    /// </summary>
    public class B_LettyWhiterock_P : Buff, IP_Hit, IP_DamageTakeChange, IP_HPChange1, IP_PlayerTurn
    {
        private int HP_change = 0;
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.HP_change.ToString())/*.Replace("&b", this.turn_count.ToString())*/;
        }
        private BattleEnemy MainBE;
        private readonly int MAXHP = SaveManager.Difficalty >= 2 ? 100 : 150;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            //if (SaveManager.Difficalty >= 2)
            //{
                if (this.MainBE == null)
                {
                    this.MainBE = (this.BChar as BattleEnemy);
                    this.MainBE.MasterBossSmallHPBar.gameObject.SetActive(true);
                }
                this.MainBE.MasterBossSmallHPBar.MainBar.fillAmount = Misc.NumToPer((float)this.MAXHP, (float)(this.MAXHP - this.HP_change)) * 0.01f;
            //}
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        private int turn_num = 0;
        //private int turn_count = 1;
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage && this.turn_num < 3 && SP.UseStatus.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer: 50) != null)
            {
                this.turn_num++;
                /*if ((turn_num % turn_count) == 0 &&*/
                //SP.UseStatus.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer: 50) != null)
                //{
                    //this.turn_num++;
                    //this.turn_count = this.turn_count < 3 ? this.turn_count++ : this.turn_count;
                    //this.turn_num = 0;
                //}
            }
        }
        public void Turn()
        {
            this.turn_num = 0;
        //    this.turn_count = 1;
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar && User.BuffFind("B_LettyWhiterock_T_0"))
            {
                if(Dmg <= 1 && this.BChar.GetStat.def > 80f)
                {
                    return 1;
                }
                else if (User.BuffFind("B_LettyWhiterock_S_0") && SaveManager.Difficalty < 2)
                {
                    return (int)(Dmg * (1 - 0.066 * User.BuffReturn("B_LettyWhiterock_T_0").StackNum));
                }
                else
                {
                    return (int)(Dmg * (1 - 0.099 * User.BuffReturn("B_LettyWhiterock_T_0").StackNum));
                }
            }
            else
            {
                return Dmg;
            }
        }
        public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
        {
            if (Char == this.BChar && NewHPNum < PreHPNum)
            {
                HP_change += PreHPNum - NewHPNum;
                while (HP_change >= MAXHP)
                {
                    HP_change -= MAXHP;
                    foreach(BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer: 50);
                        battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer: 50);
                        //battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer: 50);
                    }
                }
            }
        }
    }
}