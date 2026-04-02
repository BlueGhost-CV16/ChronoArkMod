using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public interface IP_Dodge_Koakuma
    {
        void DodgeKoakuma(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged);
    }
}
