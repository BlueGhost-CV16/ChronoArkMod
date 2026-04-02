using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CharacterDocument;
using Youmu;
using UnityEngine;

namespace Youmu
{
    public class S_Youmu_Ex : SkillExtended_Youmu
    {
        /*
        public int count = 0;
        public string oldSkill = null;
        public int buffCount = 0;
        public List<string> YoumuCard = new List<string>
        {
            "S_Youmu_2","S_Youmu_Ex_2",
            "S_Youmu_3","S_Youmu_Ex_3",
            "S_Youmu_5","S_Youmu_Ex_5",
            "S_Youmu_7","S_Youmu_Ex_7",
            "S_Youmu_8","S_Youmu_Ex_8",
            "S_Youmu_9","S_Youmu_Ex_9",
            "S_Youmu_10","S_Youmu_Ex_10",
            "S_Youmu_Rare_1", "S_Youmu_Ex_Rare_1" ,
            "S_Youmu_Rare_2", "S_Youmu_Ex_Rare_2" ,
            "S_Youmu_Rare_3", "S_Youmu_Ex_Rare_3" 
        };
        public Dictionary<string, string> Dict = new Dictionary<string, string>
        {
            { "S_Youmu_2", "S_Youmu_Ex_2" },
            { "S_Youmu_3", "S_Youmu_Ex_3" },
            { "S_Youmu_5", "S_Youmu_Ex_5" },
            { "S_Youmu_7", "S_Youmu_Ex_7" },
            { "S_Youmu_8", "S_Youmu_Ex_8" },
            { "S_Youmu_9", "S_Youmu_Ex_9" },
            { "S_Youmu_10", "S_Youmu_Ex_10" },
            { "S_Youmu_Rare_1", "S_Youmu_Ex_Rare_1" },
            { "S_Youmu_Rare_2", "S_Youmu_Ex_Rare_2" },
            { "S_Youmu_Rare_3", "S_Youmu_Ex_Rare_3" }
        };
        public Dictionary<string, string> Dict1 = new Dictionary<string, string>
        {
            { "S_Youmu_Ex_2", "S_Youmu_2" },
            { "S_Youmu_Ex_3", "S_Youmu_3" },
            { "S_Youmu_Ex_5", "S_Youmu_5" },
            { "S_Youmu_Ex_7", "S_Youmu_7" },
            { "S_Youmu_Ex_8", "S_Youmu_8" },
            { "S_Youmu_Ex_9", "S_Youmu_9" },
            { "S_Youmu_Ex_10", "S_Youmu_10" },
            { "S_Youmu_Ex_Rare_1", "S_Youmu_Rare_1" },
            { "S_Youmu_Ex_Rare_2", "S_Youmu_Rare_2" },
            { "S_Youmu_Ex_Rare_3", "S_Youmu_Rare_3" },
        };
        public Dictionary<string, int> Dict2 = new Dictionary<string, int>
        {
            { "S_Youmu_2", 3 },
            { "S_Youmu_Ex_2", 3 },
            { "S_Youmu_3", 2 },
            { "S_Youmu_Ex_3", 2 },
            { "S_Youmu_5", 4 },
            { "S_Youmu_Ex_5", 4 },
            { "S_Youmu_7", 3 },
            { "S_Youmu_Ex_7", 3 },
            { "S_Youmu_8", 1 },
            { "S_Youmu_Ex_8", 1 },
            { "S_Youmu_9", 4 },
            { "S_Youmu_Ex_9", 4 },
            { "S_Youmu_10", 2 },
            { "S_Youmu_Ex_10", 2 },
            { "S_Youmu_Rare_1", 5 },
            { "S_Youmu_Rare_2", 5 },
            { "S_Youmu_Rare_3", 5 }
        };
        public override void Init()
        {
            base.Init();
            if (count == 0)
            {
                this.oldSkill = this.MySkill.MySkill.KeyID;
                count = 1;
            }
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count += 1;
            if (Fixed_count >= 12)
            {
                Fixed_count = 0;
                if (this.BChar.BuffFind("B_Youmu_P") && this.buffCount != this.BChar.BuffReturn("B_Youmu_P").StackNum)
                {
                    foreach (string card in YoumuCard)
                    {
                        if (this.MySkill.MySkill.KeyID == card)
                        {
                            if (this.oldSkill == this.MySkill.MySkill.KeyID)
                            {
                                if (BChar.BuffReturn("B_Youmu_P").StackNum >= Dict2[this.oldSkill])
                                {
                                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                                    UnityEngine.Object.Destroy(obj, 1f);
                                    SkillChange(Dict[this.oldSkill]);
                                    Debug.Log("符卡层数达到，" + this.oldSkill);
                                }
                            }
                            else
                            {
                                if (BChar.BuffReturn("B_Youmu_P").StackNum < Dict2[Dict1[this.MySkill.MySkill.KeyID]])
                                {
                                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                                    UnityEngine.Object.Destroy(obj, 1f);
                                    SkillChange(Dict1[this.MySkill.MySkill.KeyID]);
                                    Debug.Log("符卡被消耗" + this.MySkill.MySkill.KeyID);
                                }
                            }
                        }
                    }
                    this.buffCount = this.BChar.BuffReturn("B_Youmu_P").StackNum;
                }
                Debug.Log("当前符卡为" + this.MySkill.MySkill.KeyID);
            }
        }
        public void SkillChange(string target)
        {
            foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
            {
                foreach (string item in MySkill.MySkill.SkillExtended)
                {
                    if (item.Contains(allExtended.Name))
                    {
                        allExtended.SelfDestroy();
                    }
                }
            }
            Type type = Type.GetType("Youmu." + target);
            SkillExtended_Youmu skillExtended_Youmu = (SkillExtended_Youmu)Activator.CreateInstance(type);
            GDESkillData gDESkillData = new GDESkillData(target);
            MySkill.Init(gDESkillData, BChar, BChar.MyTeam);
            if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
            {
                MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
            }
            if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
            {
                MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_enemy);
            }
            if (gDESkillData.Effect_Target != null)
            {
                MySkill.MySkill.Effect_Target = gDESkillData.Effect_Target;
            }
            if (gDESkillData.Effect_Self != null)
            {
                MySkill.MySkill.Effect_Self = gDESkillData.Effect_Self;
            }
            (skillExtended_Youmu as S_Youmu_Ex).oldSkill = oldSkill;
            MySkill.ExtendedAdd(skillExtended_Youmu);
            MySkill.Image_Skill = gDESkillData.Image_0_Path;
            MySkill.Image_Button = gDESkillData.Image_1_Path;
            MySkill.Image_Basic = gDESkillData.Image_2_Path;
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
        }
        public IEnumerator SpellCardChange(int num)
        {
            if (BChar.BuffFind("B_Youmu_P"))
            {
                for (int i = 0; i < num; i++)
                {
                    this.BChar.BuffReturn("B_Youmu_P").SelfStackDestroy();
                }
            }
            yield break;
        }
        */
    }
}
