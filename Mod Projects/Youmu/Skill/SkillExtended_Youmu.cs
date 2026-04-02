using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Youmu
{
    public class SkillExtended_Youmu : Skill_Extended
    {
        public bool NoUsedDeck = false;
        public List<string> YoumuCard = new List<string>
        {
            "S_Youmu_2","S_Youmu_Ex_2",
            "S_Youmu_3","S_Youmu_Ex_3",
            "S_Youmu_5","S_Youmu_Ex_5",
            "S_Youmu_7","S_Youmu_Ex_7",
            "S_Youmu_8","S_Youmu_Ex_8_0","S_Youmu_Ex_8_1",
            "S_Youmu_9","S_Youmu_Ex_9",
            "S_Youmu_10","S_Youmu_Ex_10",
            "S_Youmu_R_1", "S_Youmu_Ex_R_1",
            "S_Youmu_R_2", "S_Youmu_Ex_R_2",
            "S_Youmu_R_3", "S_Youmu_Ex_R_3", 
            "S_Youmu_LucyD_1", "S_Youmu_Ex_LucyD_1"
        };
        public List<string> Except_List = new List<string>
        {
            "SE_Youmu_5","SE_Youmu_9"
        };
        //public Dictionary<string, string> Dict_SC = new Dictionary<string, string>
        //{
        //    { "S_Youmu_2", "S_Youmu_Ex_2" },
        //    { "S_Youmu_3", "S_Youmu_Ex_3" },
        //    { "S_Youmu_5", "S_Youmu_Ex_5" },
        //    { "S_Youmu_7", "S_Youmu_Ex_7" },
        //    { "S_Youmu_8", "S_Youmu_Ex_8" },
        //    { "S_Youmu_9", "S_Youmu_Ex_9" },
        //    { "S_Youmu_10", "S_Youmu_Ex_10" },
        //    { "S_Youmu_R_1", "S_Youmu_Ex_R_1" },
        //    { "S_Youmu_R_2", "S_Youmu_Ex_R_2" },
        //    { "S_Youmu_R_3", "S_Youmu_Ex_R_3" },
        //    { " ", " " },
        //};
        //public Dictionary<string, string> Dict_NSC = new Dictionary<string, string>
        //{
        //    { "S_Youmu_Ex_2", "S_Youmu_2" },
        //    { "S_Youmu_Ex_3", "S_Youmu_3" },
        //    { "S_Youmu_Ex_5", "S_Youmu_5" },
        //    { "S_Youmu_Ex_7", "S_Youmu_7" },
        //    { "S_Youmu_Ex_8", "S_Youmu_8" },
        //    { "S_Youmu_Ex_9", "S_Youmu_9" },
        //    { "S_Youmu_Ex_10", "S_Youmu_10" },
        //    { "S_Youmu_Ex_R_1", "S_Youmu_R_1" },
        //    { "S_Youmu_Ex_R_2", "S_Youmu_R_2" },
        //    { "S_Youmu_Ex_R_3", "S_Youmu_R_3" },
        //    { " ", " " },
        //};
        //public Dictionary<string, int> Dict_cost = new Dictionary<string, int>
        //{
        //    { " ", 5 },
        //    { "S_Youmu_2", 3 },
        //    { "S_Youmu_Ex_2", 3 },
        //    { "S_Youmu_3", 2 },
        //    { "S_Youmu_Ex_3", 2 },
        //    { "S_Youmu_5", 4 },
        //    { "S_Youmu_Ex_5", 4 },
        //    { "S_Youmu_7", 3 },
        //    { "S_Youmu_Ex_7", 3 },
        //    { "S_Youmu_8", 1 },
        //    { "S_Youmu_Ex_8", 1 },
        //    { "S_Youmu_9", 4 },
        //    { "S_Youmu_Ex_9", 4 },
        //    { "S_Youmu_10", 2 },
        //    { "S_Youmu_Ex_10", 2 },
        //    { "S_Youmu_R_1", 5 },
        //    { "S_Youmu_R_2", 5 },
        //    { "S_Youmu_R_3", 5 }
        //};
        public IEnumerator UseSuperCard(BattleChar battleChar, int Num)
        {
            yield return null;
            EX_ability_Youmu.SpellCardChange(-Num, battleChar);
            yield break;
        }
        public void SkillChange(string target)
        {
            foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
            {
                foreach (string item in MySkill.MySkill.SkillExtended)
                {
                    if (item.Contains(allExtended.Name) && !Except_List.Contains(item))
                    {
                        allExtended.SelfDestroy();
                    }
                }
            }
            Type type = Type.GetType("Youmu." + target);
            SkillExtended_Youmu skillExtended_Youmu = (SkillExtended_Youmu)Activator.CreateInstance(type);
            GDESkillData gDESkillData = new GDESkillData(target)
            {
                KeyID = target,
                //AutoDelete = MySkill.AutoDelete,
                //Target = MySkill.MySkill.Target,
            };
            //UnityEngine.Debug.Log(MySkill.MySkill.AutoDelete);
            MySkill.Init(gDESkillData, BChar, BChar.MyTeam);
            //if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy)
            //{
            //    MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
            //}
            //if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_all_enemy)
            //{
            //    MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_enemy);
            //}
            MySkill.MySkill.Target = new GDEs_targettypeData(gDESkillData.Target.Key);
            //if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
            //{
            //    MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
            //}
            //if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
            //{
            //    MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_enemy);
            //}
            if (gDESkillData.Effect_Target != null)
            {
                MySkill.MySkill.Effect_Target = gDESkillData.Effect_Target;
            }
            if (gDESkillData.Effect_Self != null)
            {
                MySkill.MySkill.Effect_Self = gDESkillData.Effect_Self;
            }
            //(skillExtended_Youmu as S_Youmu_10).oldSkill = oldSkill;
            MySkill.ExtendedAdd(skillExtended_Youmu);
            MySkill.Image_Skill = gDESkillData.Image_0_Path;
            MySkill.Image_Button = gDESkillData.Image_1_Path;
            MySkill.Image_Basic = gDESkillData.Image_2_Path;
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
        }
    }
}
