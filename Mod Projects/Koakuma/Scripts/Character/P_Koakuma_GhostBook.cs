using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class P_Koakuma_GhostBook : P_Koakuma_Doll
    {
        public override List<string> GetSelfBuff()
        {
            List<string> selfBuff = base.GetSelfBuff();
            selfBuff.Add("B_Koakuma_GhostBook_Ally_P");
            return selfBuff;
        }
        public override void PassiveStatSet(BattleChar battlechar)
        {
            base.PassiveStatSet(battlechar);
            if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_R_1>() != null)
            {
                this.MyChar.OriginStat.atk = (int)(0.77f * base.GetStatOfMaster.atk);
                this.MyChar.OriginStat.reg = (int)(0.77f * base.GetStatOfMaster.reg);
                this.MyChar.OriginStat.maxhp = (int)Math.Max(1, 0.77f * base.GetStatOfMaster.maxhp);
                this.MyChar.Hp = this.MyChar.OriginStat.maxhp;
            }
            else
            {
                this.MyChar.OriginStat.atk = (int)(0.4f * base.GetStatOfMaster.atk);
                this.MyChar.OriginStat.reg = (int)(0.4f * base.GetStatOfMaster.reg);
                this.MyChar.OriginStat.maxhp = (int)Math.Max(1, 0.4f * base.GetStatOfMaster.maxhp);
                this.MyChar.Hp = this.MyChar.OriginStat.maxhp;
            }
        }
    }
}
