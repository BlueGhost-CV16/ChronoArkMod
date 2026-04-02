using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorBossMod_Remake
{
    public interface IP_Dodge_Operator
    {
        void DodgeOperator(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged);
    }
}
