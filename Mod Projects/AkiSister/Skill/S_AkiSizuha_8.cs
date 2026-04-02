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
	/// 叶符「纷乱的落叶」
	/// 「红叶共鸣」：使用后恢复1点费用。
	/// 给手中的所有技能增加「红叶标记」，那之后，根据手牌中拥有「红叶标记」的技能数量，获得等量的交换次数。
	/// </summary>
    public class S_AkiSizuha_8 : Skill_Extended_Aki
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> list = new List<Skill>();
            List<GDESkillData> list2 = new List<GDESkillData>();
            foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
            {
                if (gdeskillData.User == Targets[0].Info.KeyData && !gdeskillData.Disposable && !gdeskillData.Except)
                {
                    list2.Add(gdeskillData);
                }
            }
            list2.RemoveAll((GDESkillData x) => Targets[0].Info.SkillDatas.Any((CharInfoSkillData y) => y.SkillInfo.KeyID == x.KeyID) || Targets[0].Info.BasicSkill.SkillInfo.KeyID == x.KeyID || x.KeyID == "S_AkiSizuha_8");
            if (list2.Count > 0)
            {
                foreach (GDESkillData gdeskillData2 in list2)
                {
                    if (gdeskillData2 != null && !gdeskillData2.KeyID.IsNullOrEmpty())
                    {
                        Skill skill = Skill.TempSkill(gdeskillData2.KeyID, Targets[0], BattleSystem.instance.AllyTeam).CloneSkill(false, null, null, false);
                        skill.isExcept = true;
                        Skill_Extended skill_Extended = new Skill_Extended
                        {
                            APChange = -1
                        };
                        skill.ExtendedAdd(skill_Extended);
                        EX_AkiSizuha_P.LeafAdd(skill);
                        list.Add(skill);
                    }
                }
                if (list.Count > 0)
                {
                    BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del), ScriptLocalization.System_SkillSelect.CreateSkill));
                }
            }
        }
        public void Del(SkillButton Mybutton)
        {
            Skill skill = Mybutton.Myskill;
            EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar);
            BattleSystem.instance.AllyTeam.Add(skill, true);
        }
    }
}