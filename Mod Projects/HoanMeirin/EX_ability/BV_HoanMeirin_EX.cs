using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace HoanMeirin
{
    public class BV_HoanMeirin_EX : IP_SkillUseHand_Team, IP_TurnEnd
    {
        public BV_HoanMeirin_EX()
        {
            this.Charged_Count = 0;
            this.Dia_sleep = false;
            this.Dia_normal = false;
        }
        public int Charged_Count = 0;
        public bool Dia_sleep = false;
        public bool Dia_normal = false;
        [XmlIgnore]
        public BattleChar MainChar = null;
        public bool Skill_Used = false;
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == MainChar && skill.IsDamage)
            {
                this.Skill_Used = true;
            }
        }
        public void TurnEnd()
        {
            Skill_Used = false;
        }
    }
}
