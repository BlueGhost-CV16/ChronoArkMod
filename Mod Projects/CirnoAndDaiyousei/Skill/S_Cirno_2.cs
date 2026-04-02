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
	/// 冰块「Cold Sprinkler」
	/// </summary>
    public class S_Cirno_2 : Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Daiyousei_EX"))
            {
                //Debug.Log("添加露西隐藏buff");
                BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Daiyousei_EX", BChar);
            }
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        //public override void Special_PointerEnter(BattleChar Char)
        //{
        //    base.Special_PointerEnter(Char);
        //    this.MySkill.MySkill.Effect_Target.DMG_Per = 99;
        //    if (Char.Info.Ally)
        //    {
        //        this.MySkill.MySkill.Effect_Target.DMG_Per = 0;
        //    }
        //}
        //public override void Init()
        //{
        //    this.MySkill.MySkill.Effect_Target.DMG_Per = 99;
        //    base.Init();
        //}
        //public override void HandInit()
        //{
        //    this.MySkill.MySkill.Effect_Target.DMG_Per = 99;
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].Info.Ally)
            {
                //SkillBasePlus.Target_BaseDMG = 0;
                //Target = Targets[0];
                BattleSystem.instance.AllyTeam.AP += 1;
                BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(this.Del),
                  ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            }
            //else
            //{
            //    //this.MySkill.MySkill.Effect_Target.DMG_Per = 99;
            //    //BattleSystem.DelayInput(BuffAdd(Targets[0]));
            //}
            //BattleSystem.DelayInputAfter(Remove());
        }
        private void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
            Skill skill = Mybutton.Myskill.CloneSkill(true, Mybutton.Myskill.Master);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_Cirno_Explorer_R_3_0"))
                {
                    skill._AP = 0;
                }
            }
            BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, skill);
            Mybutton.Myskill.Master.BuffAdd("B_Cirno_T_1", this.BChar, PlusTagPer: 10);
            //if (Mybutton.Myskill.Master == Target)
            //{
            //    BattleSystem.DelayInputAfter(this.BuffRemove(Target));
            //}
            new WaitForSecondsRealtime(0.1f);
        }
        //public IEnumerator BuffAdd(BattleChar Target)
        //{
        //    yield return null;
        //    Target.BuffAdd("B_Cirno_0", this.BChar);
        //    Target.BuffAdd("B_Cirno_0", this.BChar);
        //    yield break;
        //}
        //public IEnumerator Remove()
        //{
        //    yield return null;
        //    this.MySkill.MySkill.Effect_Target.DMG_Per = 99;
        //    yield break;
        //}
        //private BattleChar Target = null;
    }
}