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
    /// 翡翠的加护
    /// 保护体力极限。
    /// </summary>
    public class B_Koakuma_P_11_1 : Buff//, IP_Healed
    {
        public int Buff_Num = 1;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.Damage = Buff_Num * -3;
            this.PlusStat.HEALTaken = Buff_Num * (-3f);
            this.PlusStat.DMGTaken = Buff_Num * 3f;
        }
        //public override string DescExtended()
        //{
        //    return base.DescExtended().Replace("&Name", this.Usestate_F.Info.Name.ToString());
        //}
        //public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        //{
        //    if (Healer == this.Usestate_F && HealedChar == this.BChar)
        //    {
        //        Buff_Num++;
        //        this.PlusPerStat.Damage = Buff_Num * 8;
        //        this.PlusStat.HEALTaken = Buff_Num * (-8f);
        //    }
        //}
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if ((!this.MyChar?.Ally ?? false) && (!this.Usestate_F?.IsDead ?? false)  && (!this.BChar?.IsDead ?? false))
            {
                Buff buff = this.BChar.BuffAdd("B_Koakuma_P_11_1", Usestate_F, PlusTagPer: Buff_Num * 10);
                if (buff != null)
                {
                    (buff as B_Koakuma_P_11_1).Buff_Num = this.Buff_Num + 1;
                }
            }
        }
    }
}