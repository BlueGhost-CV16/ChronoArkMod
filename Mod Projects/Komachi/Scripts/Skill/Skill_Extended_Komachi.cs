using ChronoArkMod;
using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Komachi
{
    /// <summary>
    /// 技能基类
    /// </summary>
    public class Skill_Extended_Komachi : Skill_Extended
    {
        public BV_Komachi_Distance MainP;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_WitchBoss_Ex_0).Particle_Path;
        }
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            base.BattleStartDeck(Skills_Deck);
            if (BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Komachi_Distance());
                if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Komachi_P"))
                {
                    UnityEngine.Debug.Log("添加露西buff");
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Komachi_P", BattleSystem.instance.AllyTeam.LucyChar);
                }
            }
            MainP = BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>();
        }
        public bool MainPCheck()
        {
            if (this.MainP == null)
            {
                this.MainP = BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>();
            }
            return this.MainP != null;
        }
        //IEnumerator Buffadd()
        //{
        //    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Komachi_P", BattleSystem.instance.AllyTeam.LucyChar);
        //    yield return null;
        //}
        private int fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            fixed_count++;
            if (fixed_count > 20)
            {
                fixed_count = 0;
                if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Count != 0 && MainPCheck())
                {
                    if (MainP.Distance_Check(Distance_Left, Distance_Right))
                    {
                        base.SkillParticleOn();
                        Distance_Changed = true;
                        if (Distance_Named)
                        {
                            SkillChange(this.MySkill.MySkill.KeyID + "_Ex");
                            //this.MySkill.MySkill.Name = CustomMethods.Komachi_Localization("Skill/Name/" + this.MySkill.MySkill.KeyID + "_L");
                            //this.MySkill.Image_Skill = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_L_Skill");
                            //this.MySkill.Image_Button = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_L_Button");
                            //this.MySkill.Image_Basic = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_L_Basic");
                        }
                    }
                    else
                    {
                        base.SkillParticleOff();
                        Distance_Changed = false;
                        if (Distance_Named)
                        {
                            SkillChange(this.MySkill.MySkill.KeyID);
                            //this.MySkill.MySkill.Name = CustomMethods.Komachi_Localization("Skill/Name/" + this.MySkill.MySkill.KeyID + "_N");
                            //this.MySkill.Image_Skill = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_N_Skill");
                            //this.MySkill.Image_Button = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_N_Button");
                            //this.MySkill.Image_Basic = CustomMethods.Komachi_Localization("Skill/Image/" + this.MySkill.MySkill.KeyID + "_N_Basic");
                        }
                    }
                    if (Skill_Name != this.MySkill.MySkill.Name && MainP.Distance_Change)
                    {
                        BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                        Skill_Name = this.MySkill.MySkill.Name;
                    }
                }
            }
        }
        public void SkillChange(string target)
        {
            GDESkillData gDESkillData = new GDESkillData(target)
            {
                KeyID = target,
            };
            this.MySkill.MySkill.Name = gDESkillData.Name;
            MySkill.Image_Skill = gDESkillData.Image_0_Path;
            MySkill.Image_Button = gDESkillData.Image_1_Path;
            MySkill.Image_Basic = gDESkillData.Image_2_Path;
        }
        public int Distance_Left = 0;
        public int Distance_Right = 0;
        public bool Distance_Named = true;
        public bool Distance_Changed = false;
        public string Skill_Name = "";
    }
}
