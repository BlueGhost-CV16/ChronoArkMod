using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkiSister
{
    public interface IP_Dodge_Aki
    {
        void DodgeAki(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged);
    }
}
