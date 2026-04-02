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
using static CharacterDocument;
namespace AkiSister
{
	/// <summary>
	/// 秋符「Autumn Sky」
	/// 
	/// 
	/// </summary>
    public class S_AkiMinoriko_5 : Skill_Extended_Aki
    {
        private bool NoFlowers = false;
        public override void Init()
        {
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (BattleSystem.instance != null && this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.MySkill.KeyID == "S_AkiMinoriko_P") == null)
            {
                base.SkillParticleOn();
                this.NoFlowers = true;
            }
            else
            {
                base.SkillParticleOff();
                this.NoFlowers = false;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (NoFlowers)
            {
                List<Skill> list = new List<Skill>();
                List<GDESkillData> list2 = new List<GDESkillData>();
                foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
                {
                    if (gdeskillData.User == this.BChar.Info.KeyData && !gdeskillData.Disposable && !gdeskillData.Except)
                    {
                        list2.Add(gdeskillData);
                    }
                }
                list2.RemoveAll((GDESkillData x) => this.BChar.Info.SkillDatas.Any((CharInfoSkillData y) => y.SkillInfo.KeyID == x.KeyID) || this.BChar.Info.BasicSkill.SkillInfo.KeyID == x.KeyID || x.KeyID == "S_AkiMinoriko_5");
                if (list2.Count > 0)
                {
                    foreach (GDESkillData gdeskillData2 in list2)
                    {
                        if (gdeskillData2 != null && !gdeskillData2.KeyID.IsNullOrEmpty())
                        {
                            Skill skill = Skill.TempSkill(gdeskillData2.KeyID, this.BChar, BattleSystem.instance.AllyTeam).CloneSkill(false, null, null, false);
                            skill.isExcept = true;
                            //Skill_Extended skill_Extended = new Skill_Extended
                            //{
                            //    APChange = -1
                            //};
                            //skill.ExtendedAdd(skill_Extended);
                            EX_AkiMinoriko_P.PotatoAdd(skill);
                            list.Add(skill);
                        }
                    }
                    if (list.Count > 0)
                    {
                        BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del), ScriptLocalization.System_SkillSelect.CreateSkill));
                    }
                }
            }
            else
            {
                BattleSystem.instance.AllyTeam.ForceDraw(this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.MySkill.KeyID == "S_AkiMinoriko_P"));
            }
            //for (int i = BattleSystem.instance.AllyTeam.Skills.Count - 1; i >= 0; i--)
            //{
            //    if (!EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
            //    {
            //        EX_AkiMinoriko_P.PotatoAdd(BattleSystem.instance.AllyTeam.Skills[i]);
            //        break;
            //    }
            //}
            //EX_AkiMinoriko_P.FlowerAdd(this.BChar);
            //MySkill.MySkill.Effect_Target.Buffs.Clear();
            //TargetBuff.Clear();
            //foreach (BattleChar BattleChar in Targets)
            //{
            //    if (BattleChar != this.BChar)
            //    {
            //        BattleChar.BuffAdd("B_AkiMinoriko_5_S", this.BChar, RemainTime: 2);
            //    }
            //}
        }
        public void Del(SkillButton Mybutton)
        {
            Skill skill = Mybutton.Myskill;
            BattleSystem.instance.AllyTeam.Add(skill, true);
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    base.AttackEffectSingle(hit, SP, DMG, Heal);
        //    BattleSystem.DelayInput(this.Del(hit));
        //}
        //private IEnumerator Del(BattleChar hit)
        //{
        //    //BuffTag buffTag = new BuffTag
        //    //{
        //    //    User = this.BChar,
        //    //    BuffData = new GDEBuffData("B_AkiMinoriko_5_S")
        //    //};
        //    //TargetBuff.Add(buffTag);
        //    //MySkill.MySkill.Effect_Target.Buffs.Add(new GDEBuffData("B_AkiMinoriko_5_S"));
        //    //int num = 0;
        //    //for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
        //    //{
        //    //    if (EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
        //    //    {
        //    //        num++;
        //    //    }
        //    //}
        //    //for (int i = 0; i < num; i++)
        //    //{
        //    hit.BuffAdd("B_AkiMinoriko_P_S", this.BChar, RemainTime: 2);
        //    //}
        //    yield return null;
        //}
    }
}