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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 无名「无名之叶的生长」
    /// </summary>
    public class S_Daiyousei_3 : Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 20 && BattleSystem.instance != null)
            {
                Fixed_count = 0;
                num = 0;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_Daiyousei_0"))
                    {
                        num++;
                    }
                }
                if (num > 0)
                {
                    base.SkillParticleOn();
                }
                else
                {
                    base.SkillParticleOff();
                }
            }
        }
        public override string DescExtended(string desc)
        {
            //string text;
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc).Replace("&a", num.ToString());
            }
            else
            {
                return base.DescExtended(desc).Replace("&a", "0");
            }
        }
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum((float)this.BChar.GetStat.reg, 100f)).ToString());
        //}
        //public override void Special_PointerEnter(BattleChar Char)
        //{
        //    base.Special_PointerEnter(Char);
        //    SkillBasePlus.Target_BaseDMG = 0;
        //    if (!Char.Info.Ally)
        //    {
        //        SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum((float)this.BChar.GetStat.reg, 100f);
        //    }
        //}
        public override void Init()
        {
            //SkillBasePlus.Target_BaseDMG = 0;
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        //public override void HandInit()
        //{
        //    SkillBasePlus.Target_BaseDMG = 0;
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //List<Skill> list = new List<Skill>();
            //List<Skill> list2 = new List<Skill>();
            if (num > 0)
            {
                CustomMethods.SunkedSkill(this.BChar, num, 1, Targets[0]);
                //foreach (Skill skill in this.BChar.MyTeam.Skills_UsedDeck)
                //{
                //    if (!skill.Master.IsLucyNoC && !skill.MySkill.Rare)
                //    {
                //        list.Add(skill);
                //    }
                //}
                //for (int i = 0; i < num; i++)
                //{
                //    if (list.Count != 0)
                //    {
                //        Skill item = list.Random(this.BChar.GetRandomClass().Main);
                //        list.Remove(item);
                //        list2.Add(item);
                //    }
                //}
                //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, new SkillButton.SkillClickDel(this.Del), "请选择置入牌库底的技能", true));
            }
            BattleSystem.DelayInputAfter(this.BuffAdd(Targets[0]));
            //MySkill.MySkill.Effect_Target.Buffs.Clear();
            //this.TargetBuff.Clear();
            //if (!Targets[0].Info.Ally)
            //{
            //    SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum((float)this.BChar.GetStat.reg, 100f);
            //    Targets[0].BuffAdd("B_Daiyousei_T_1", this.BChar);
            //}
            //else
            //{
            //    SkillBasePlus.Target_BaseDMG = 0;
            //    BattleSystem.DelayInput(BuffAdd(Targets[0]));
            //}
        }
        //public void Del(SkillButton Mybutton)
        //{
        //    BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Mybutton.Myskill));
        //    //BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(Mybutton.Myskill);
        //    //BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, Mybutton.Myskill);
        //    //Debug.Log("选了！");
        //}
        public IEnumerator BuffAdd(BattleChar Target)
        {
            yield return null;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar != Target)
                {
                    battleChar.BuffAdd("B_Daiyousei_0", this.BChar);
                }
            }
            yield break;
        }
        private int num = 0;
    }
}