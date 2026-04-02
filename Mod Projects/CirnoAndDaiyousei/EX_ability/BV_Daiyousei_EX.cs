using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Debug = UnityEngine.Debug;
using I2.Loc;

namespace CirnoAndDaiyousei
{
    public class BV_Daiyousei_EX
    {
        public BV_Daiyousei_EX()
        {
            this.HealedNum = 0;
            this.UsedNum = 0;
            this.HopeNum = 0;
            this.DredgeNum = 0;
            HealedChar = new List<BattleChar>();
            //Redraw_List = new List<SkillExtended_Daiyousei>();
            Redraw_EndList = new List<SkillExtended_Daiyousei>();
            Save_Skill = new List<string>();
            Save_SkillName = new List<string>();
            //NoLucyDraw = true;
            B_Daiyousei_S_R_2 = false;
        }
        public void DredgeDraw()
        {
            if (Redraw_EndList.Count != 0)
            {
                //foreach (SkillExtended_Daiyousei skill in Redraw_EndList)
                //{
                //    if (Redraw_List.Contains(skill))
                //    {
                //        CustomMethods.Redraw_End(skill);
                //    }
                //}
                for (int i = 0; i < Redraw_EndList.Count; i++)
                {
                    if (Redraw_EndList[i].MySkill.MySkill.KeyID != "S_Daiyousei_R_1")
                    {
                        CustomMethods.Redraw_End(this.Redraw_EndList[i]);
                    }
                    else
                    {
                        CustomMethods.Redraw_End1(this.Redraw_EndList[i]);
                    }
                }
                //if (Redraw_EndList.Count == 1)
                //{
                //    CustomMethods.Redraw_End(this.Redraw_EndList[0]);
                //}
                //else
                //{
                //    List<Skill> list = new List<Skill>();
                //    foreach (SkillExtended_Daiyousei skillExtended_Daiyousei in this.Redraw_EndList)
                //    {
                //        list.Add(skillExtended_Daiyousei.MySkill);
                //    }
                //    BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(CustomMethods.Redraw_End_Del), "请选择触发再起的技能", true));
                //}
                this.Redraw_EndList.Clear();
                //this.Redraw_List.Clear();
            }
        }
        public void TurnClear()
        {
            this.HealedNum = 0;
            this.UsedNum = 0;
            this.HopeNum = 0;
            this.DredgeNum = 0;
            HealedChar.Clear();
            //Redraw_List.Clear();
            Redraw_EndList.Clear();
            //NoLucyDraw = true;
        }
        public void BattleClear()
        {
            this.HealedNum = 0;
            this.UsedNum = 0;
            this.HopeNum = 0;
            this.DredgeNum = 0;
            HealedChar.Clear();
            //Redraw_List.Clear();
            Redraw_EndList.Clear();
            Save_Skill.Clear();
            Save_SkillName.Clear();
            //NoLucyDraw = true;
            B_Daiyousei_S_R_2 = false;
        }
        public void CharAdd(BattleChar battleChar)
        {
            if (!HealedChar.Contains(battleChar))
            {
                HealedChar.Add(battleChar);
            }
        }
        public void SkillAdd(Skill skill)
        {
            if(!Save_Skill.Contains(skill.MySkill.KeyID))
            {
                Save_Skill.Add(skill.MySkill.KeyID);
                Save_SkillName.Add(skill.MySkill.Name);
            }
        }
        public int HealedNum;
        public int UsedNum;
        public int HopeNum;
        public int DredgeNum;
        public List<BattleChar> HealedChar;
        //public List<SkillExtended_Daiyousei> Redraw_List;
        public List<SkillExtended_Daiyousei> Redraw_EndList;
        public List<string> Save_Skill;
        public List<string> Save_SkillName;
        //public bool NoLucyDraw;
        public bool B_Daiyousei_S_R_2;
    }
}
