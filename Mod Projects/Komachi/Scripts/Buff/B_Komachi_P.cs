using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
namespace Komachi
{
    /// <summary>
    /// 距离
    /// </summary>
    public class B_Komachi_P : Buff, IP_BuffObject_Updata_Komachi, IP_BattleEnd
    {
        BV_Komachi_Distance MainP;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Komachi_Distance());
                }
                MainP = BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>();
            }
            BasicMethods.CustomMethods.AddBattleCharIReturnFunction(new Action<Type, BattleChar, List<object>>(Komachi_Ireturn));
            //this.Distance = 0;
        }
        public bool MainPCheck()
        {
            if (this.MainP == null)
            {
                this.MainP = BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>();
            }
            return this.MainP != null;
        }
        public override string DescExtended()
        {
            string text = "";
            if (BattleSystem.instance != null && MainPCheck() && MainP.Distance_ExceptSkill_Name.Count > 0)
            {
                for (int i = 0; i < MainP.Distance_ExceptSkill_Name.Count; i++)
                {
                    text += "\n" + MainP.Distance_ExceptSkill_Name[i];
                }
            }
            return base.DescExtended().Replace("&a", MainP.Distance_Count()).Replace("&b", text);
        }
        public void BuffObject_Updata(BuffObject obj)
        {
            obj.StackText.text = MainP.Distance_Count();
                //MainP.Distance_Front.ToString();
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            fixed_count++;
            if (fixed_count > 20 && MainPCheck())
            {
                fixed_count = 0;
                if (MainP.Distance_Change)
                {
                    //Debug.Log("判定距离");
                }
                MainP.Distance_Change = false;
                int num = 0;
                if (BattleSystem.instance.AllyTeam.Skills.Count > 0)
                {
                    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                    {
                        if (!MainP.Distance_ExceptSkill_Keyid.Contains(skill.MySkill.KeyID))
                        {
                            num++;
                        }
                    }
                }
                if (MainP.Distance_Front != num)
                {
                    if (MainP.Distance_Front > num)
                    {
                        MainP.Distance_Change = true;
                    }
                    MainP.Distance_Front = num;
                    //Debug.Log("不包括无视的技能，当前距离为(Distance_Front)：" + MainP.Distance_Front);
                }
                if (SkillCount_hand != BattleSystem.instance.AllyTeam.Skills.Count)
                {
                    if (SkillCount_hand > BattleSystem.instance.AllyTeam.Skills.Count)
                    {
                        MainP.Distance_Change = true;
                    }
                    //MainP.Distance_Change = true;
                    SkillCount_hand = BattleSystem.instance.AllyTeam.Skills.Count;
                    MainP.Distance_Back = BattleSystem.instance.AllyTeam.Skills.Count;
                    //Debug.Log("包括无视的技能，当前距离为(Distance_Back)：" + MainP.Distance_Back);
                }
                MainP.Distance_Ex.Clear();
                if(BattleSystem.instance.CastSkills.Count > 0)
                {
                    foreach (CastingSkill castingSkill in BattleSystem.instance.CastSkills)
                    {
                        if (castingSkill.skill.MySkill.KeyID == "S_Komachi_2" && !MainP.Distance_Ex.Contains(castingSkill.CastSpeed))
                        {
                            MainP.Distance_Ex.Add(castingSkill.CastSpeed);
                        }
                    }
                }
                if (BattleSystem.instance.SaveSkill.Count > 0)
                {
                    foreach (CastingSkill castingSkill in BattleSystem.instance.SaveSkill)
                    {
                        if (castingSkill.skill.MySkill.KeyID == "S_Komachi_2" && !MainP.Distance_Ex.Contains(castingSkill.CastSpeed))
                        {
                            MainP.Distance_Ex.Add(castingSkill.CastSpeed);
                        }
                    }
                }
                //Debug.Log("拥有的额外距离个数为：" + MainP.Distance_Ex.Count);
            }
        }
        public void BattleEnd()
        {
            //Action<Type, BattleChar, List<object>> action = new Action<Type, BattleChar, List<object>>(Komachi_Ireturn);
            BasicMethods.CustomMethods.RemoveBattleCharIReturnFunction(new Action<Type, BattleChar, List<object>>(Komachi_Ireturn));
        }
        public void Komachi_Ireturn(Type ip, BattleChar battleChar, List<object> list)
        {
            //Type t = typeof(IP_SkillUse_Team_Target);
            if (ip == typeof(IP_SkillUse_Team_Target) && battleChar.Info.KeyData == "Komachi")
            {
                foreach (CastingSkill castingSkill in BasicMethods.CustomMethods.GetCastingSkills(battleChar))
                {
                    foreach (Skill_Extended skill_Extended2 in castingSkill.skill.AllExtendeds)
                    {
                        if (skill_Extended2.CountingExtedned && skill_Extended2.OnePassive)
                        {
                            list.Add(skill_Extended2);
                        }
                    }
                }
            }
        }
        private int fixed_count = 0;
        private int SkillCount_hand = 0; 
    }
}