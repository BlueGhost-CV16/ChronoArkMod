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
using NLog.Targets;
namespace Komachi
{
	/// <summary>
	/// 断魂之镰
	/// 距离0-5：额外造成相当于目标已损失生命值20%的伤害（最大不超过自身攻击力的800%）。
	/// 距离6-10：额外造成相当于目标当前生命值20%的伤害（最大不超过自身攻击力的800%）。
	/// </summary>
    public class S_Komachi_R_1 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 10;
            base.Distance_Named = false;
        }
        public override void Special_PointerEnter(BattleChar Char)
        {
            base.Special_PointerEnter(Char);
            this.SkillBasePlusPreview.Target_BaseDMG = 0;
            if (MainP.Distance_Check(0, 5))
            {
                int PlusDamage = (int)((Char.GetStat.maxhp - Char.HP) * 0.2f);
                if (PlusDamage > (int)(this.BChar.GetStat.atk * 8f))
                {
                    PlusDamage = (int)(this.BChar.GetStat.atk * 8f);
                }
                this.SkillBasePlusPreview.Target_BaseDMG += PlusDamage;
            }
            if (MainP.Distance_Check(6, 10))
            {
                int PlusDamage = (int)(Char.HP * 0.2f);
                if (PlusDamage > (int)(this.BChar.GetStat.atk * 8f))
                {
                    PlusDamage = (int)(this.BChar.GetStat.atk * 8f);
                }
                this.SkillBasePlusPreview.Target_BaseDMG += PlusDamage;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.SkillBasePlus.Target_BaseDMG = 0;
            if (MainP.Distance_Check(0, 5))
            {
                int PlusDamage = (int)((Targets[0].GetStat.maxhp - Targets[0].HP) * 0.2f);
                if (PlusDamage > (int)(this.BChar.GetStat.atk * 8f))
                {
                    PlusDamage = (int)(this.BChar.GetStat.atk * 8f);
                }
                this.SkillBasePlus.Target_BaseDMG += PlusDamage;
            }
            if (MainP.Distance_Check(6, 10))
            {
                int PlusDamage = (int)(Targets[0].HP * 0.2f);
                if (PlusDamage > (int)(this.BChar.GetStat.atk * 8f))
                {
                    PlusDamage = (int)(this.BChar.GetStat.atk * 8f);
                }
                this.SkillBasePlus.Target_BaseDMG += PlusDamage;
            }
        }
        private int fixed_count = 0;
        public override void FixedUpdate()
        {
            //base.FixedUpdate();
            fixed_count++;
            if (fixed_count > 12)
            {
                fixed_count = 0;
                if (BattleSystem.instance != null && MainPCheck() && MainP.Distance_Change)
                {
                    string Skill = "";
                    if (MainP.Distance_Check(6, 10))
                    {
                        Skill = "S_Komachi_R_1_0";
                        //this.MySkill.MySkill.Name = CustomMethods.Komachi_Localization("Skill/Name/" + this.MySkill.MySkill.KeyID + "_N");
                    }
                    else
                    {
                        Skill = "S_Komachi_R_1";
                        //this.MySkill.MySkill.Name = CustomMethods.Komachi_Localization("Skill/Name/" + this.MySkill.MySkill.KeyID + "_L");
                    }
                    GDESkillData gDESkillData = new GDESkillData(Skill)
                    {
                        KeyID = Skill,
                    };
                    this.MySkill.MySkill.Name = gDESkillData.Name;
                    MySkill.Image_Skill = gDESkillData.Image_0_Path;
                    MySkill.Image_Button = gDESkillData.Image_1_Path;
                    MySkill.Image_Basic = gDESkillData.Image_2_Path;
                    //BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                    if (Skill_Name != this.MySkill.MySkill.Name)
                    {
                        BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                        Skill_Name = this.MySkill.MySkill.Name;
                    }
                }
            }
        }
    }
}