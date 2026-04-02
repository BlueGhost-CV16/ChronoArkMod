using UnityEngine;
using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoanMeirin
{
    public class Skill_Extended_HoanMeirin : Skill_Extended, IP_TurnEndButtonEnemy
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            base.BattleStartDeck(Skills_Deck);
            if (this.BChar.GetBattleValue<BV_HoanMeirin_EX>() == null)
            {
                //Debug.Log("新建BV");
                this.BChar.BattleValues.Add(new BV_HoanMeirin_EX());
            }
            this.BChar.GetBattleValue<BV_HoanMeirin_EX>().MainChar = this.BChar;
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        //public void TurnEnd()
        //{
        //    if (this.MySkill.GetIsSkillinHand && !HoanMeirin_Charged)
        //    {
        //        this._HoanMeirinCharged();
        //    }
        //}
        //private bool Skill_Used = false;
        //public void SKillUseHand_Team(Skill skill)
        //{
        //    if (skill.Master == this.BChar && skill.IsDamage)
        //    {
        //        this.Skill_Used = true;
        //    }
        //}
        public void TurnEndButtonEnemy()
        {
            if (this.MySkill.GetIsSkillinHand && !HoanMeirin_Charged && !BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>().Skill_Used/* && this.BChar.BuffFind("B_HoanMeirin_P") */)
            {
                this._HoanMeirinCharged();
            }
            //this.Skill_Used = false;
        }
        public void _HoanMeirinCharged()
        {
            if (BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>() != null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>().Charged_Count++;
            }
            HoanMeirin_Charged = true;
            this.SkillParticleOn();
            this.HoanMeirinCharged();
        }
        public virtual void HoanMeirinCharged()
        {
        }
        public bool HoanMeirin_Charged = false;
        public List<string> Except_List = new List<string>
        {
            
        };
        public void SkillChange(string target)
        {
            if (this.MySkill.GetIsSkillinHand)
            {
                UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                UnityEngine.Object.Destroy(obj, 1f);
            }
            foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
            {
                //if (allExtended is Skill_Extended_HoanMeirin)
                //{
                //    allExtended.SelfDestroy();
                //}
                foreach (string item in MySkill.MySkill.SkillExtended)
                {
                    if (item.Contains(allExtended.Name) && !Except_List.Contains(item))
                    {
                        allExtended.SelfDestroy();
                    }
                }
            }
            Type type = Type.GetType("HoanMeirin." + target);
            Skill_Extended_HoanMeirin Skill_Extended_HoanMeirin = (Skill_Extended_HoanMeirin)Activator.CreateInstance(type);
            GDESkillData gDESkillData = new GDESkillData(target)
            {
                KeyID = target,
                AutoDelete = MySkill.AutoDelete,
                Target = MySkill.MySkill.Target,
            };
            Debug.Log(MySkill.MySkill.AutoDelete);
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
            //(Skill_Extended_HoanMeirin as S_Youmu_10).oldSkill = oldSkill;
            MySkill.ExtendedAdd(Skill_Extended_HoanMeirin);
            MySkill.Image_Skill = gDESkillData.Image_0_Path;
            MySkill.Image_Button = gDESkillData.Image_1_Path;
            MySkill.Image_Basic = gDESkillData.Image_2_Path;
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
        }
    }
}
