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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 「已然忘却的妖精之乡」
    /// 可以在[冻结]状态下行动。
    /// 使用2费及以上的技能时陷入[冻结]。
    /// 受到伤害时，立即受到1（15%治疗力）点治疗。
    /// 受到治疗时，随机解除1层负面状态（不包括[冻结]）。
    /// </summary>
    public class B_Daiyousei_S_R_Ex : Buff, IP_DamageTake, IP_SkillUse_User, IP_Healed//, IP_HealChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            if (base.Usestate_L != null)
            {
                return base.DescExtended().Replace("&a", base.Usestate_L.Info.Name).Replace("&b", ((int)(base.Usestate_L.Info.get_stat.reg * 0.15f)).ToString());
            }
            else
            {
                return base.DescExtended().Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.15f)).ToString());
            }
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (SkillD.UsedApNum >= 2)
            {
                this.BChar.BuffAdd("B_Cirno_T_1", this.BChar);
            }
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (this.BChar.Info.Ally && !this.Usestate_F.IsDead && Dmg > 0)
            {
                this.BChar.Heal(Usestate_F, Usestate_F.Info.get_stat.reg * 0.15f, Usestate_F.GetCri());
            }
        }
        public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        {
            if (HealedChar == this.BChar && HealedChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true, false).Count != 0)
            {
                //List<bool> IsDot = new List<bool>()
                //{
                //    true, false
                //};
                //List<Buff> AllDebuff = HealedChar.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, true, false);
                //List<Buff> AllDot = HealedChar.GetBuffs(BattleChar.GETBUFFTYPE.DOT, true, false);
                //List<Buff> list = new List<Buff>();
                //list.AddRange(AllDebuff);
                //list.AddRange(AllDot);
                //foreach (Buff Buff in list)
                //{
                //    if (Buff.BuffData.Key == "B_Cirno_T_1")
                //    {
                //        AllDebuff.Remove(Buff);
                //    }
                //}
                if (RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, 50))
                {
                    HealedChar?.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, true, false)?.Random(this.BChar.GetRandomClass().Main)?.SelfStackDestroy();
                }
                else
                {
                    HealedChar?.GetBuffs(BattleChar.GETBUFFTYPE.DOT, true, false)?.Random(this.BChar.GetRandomClass().Main)?.SelfStackDestroy();
                }
            }
        }
        //public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        //{
        //    if (HealedChar == this.BChar && HealNum > 0)
        //    {
        //        HealNum += 1;
        //    }
        //}
    }
}