using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkiSister
{
    public class Boss_AkiSister_Value : CustomValue
    {
        public Boss_AkiSister_Value()
        {
            this.RemoveBoss = false;
            this.eventselect = false;
        }
        public bool RemoveBoss;
        public bool eventselect;
    }
}
