using GameDataEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class Skill_Extended_MagicBook : Skill_Extended_Koakuma
    {
        public bool Koakuma_Named = false;
        public List<string> MagicBook_List = new List<string>();
        public override void Init()
        {
            base.Init();
            this.ChoiceSkillList = new List<string>();
            //SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_10_Ex).Particle_Path;
        }
        public override string DescExtended(string desc)
        {
            string list = "";
            foreach (string item in MagicBook_List)
            {
                list += "-" + item + "\n";
            }
            return base.DescExtended(desc).Replace("&List", list);
        }
        public void _KoakumaNamed()
        {
            Koakuma_Named = true;
            //this.SkillParticleOn();
            this.KoakumaNamed();
        }
        public virtual void KoakumaNamed()
        {
        }
        public void ChoiceSkillList_Add(string skill)
        {
            if (!this.ChoiceSkillList.Contains(skill))
            {
                this.ChoiceSkillList.Add(skill);
            }
            if (!this.MagicBook_List.Contains(Skill.TempSkill(skill).MySkill.Name))
            {
                this.MagicBook_List.Add(Skill.TempSkill(skill).MySkill.Name);
            }
        }
        //public override void KoakumaReaded()
        //{
        //    base.KoakumaReaded();
        //    BattleSystem.instance.AllyTeam.Draw();
        //}
    }
}
