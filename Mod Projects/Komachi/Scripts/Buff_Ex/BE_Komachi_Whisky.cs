using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Komachi
{
    public class BE_Komachi_Whisky : Buff_Ex
    {
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (/*this.MainBuff.BuffIcon == null || !this.MainBuff.BuffIcon.activeInHierarchy || */!this.MainBuff.BuffData.Debuff || this.BChar.IsDead)
            {
                return;
            }
            try
            {
                if (this.BChar == BattleSystem.instance.AllyTeam.LucyChar || this.BChar == BattleSystem.instance.AllyTeam.DummyChar ||
                    this.Usestate_L == BattleSystem.instance.AllyTeam.LucyChar || this.Usestate_L == BattleSystem.instance.AllyTeam.DummyChar)
                {
                    return;
                }
                if (this.BChar?.Info?.Ally ?? false)
                {
                    this.BChar?.Heal(this?.Usestate_L, (int)(this?.Usestate_L?.GetStat.atk * 0.3), false);
                }
                else
                {
                    this.BChar?.Damage(this?.Usestate_L, (int)(this?.Usestate_L?.GetStat.atk * 0.3), false, true);
                }
            }
            catch
            {

            }
        }
        //public override void BuffStat()
        //{
        //    base.BuffStat();
        //    if (this.MainBuff != null)
        //    {
        //        this.PlusStat = Stat.Statmultiplication(this.MainBuff.PlusStat, -0.5f);
        //        this.PlusPerStat = PerStat.Statmultiplication(this.MainBuff.PlusPerStat, -0.5f);
        //    }
        //}
    }
}
