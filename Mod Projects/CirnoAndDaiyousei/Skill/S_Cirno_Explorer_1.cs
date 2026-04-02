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

namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 探符「探测分析」
	/// 按顺序猜测牌库顶三张牌的费用，并根据正确的次数依次执行以下效果。
	/// 0次：消耗1层“勇气”，抽取1个技能。
	/// 1次：进行1次探底，如果选择的技能的拥有者为自己，抽取该技能。
	/// 2次：消耗1层“勇气”，给予指向的敌人1层“探测！”。
	/// 3次：选择牌库中一个技能，使其费用变为0并加入手牌。
	/// </summary>
    public class S_Cirno_Explorer_1:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Choose_Count = 0;
            True_Num = 0;
            Target = Targets[0];
            this.Del();
        }
        private void Del()
        {
            List<Skill> list = new List<Skill>
            {
                Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_0, this.MySkill.Master, this.MySkill.Master.MyTeam),
                Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_1, this.MySkill.Master, this.MySkill.Master.MyTeam),
                Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_2, this.MySkill.Master, this.MySkill.Master.MyTeam),
                Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_3plus, this.MySkill.Master, this.MySkill.Master.MyTeam)
            };
            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del1),
              ScriptLocalization.System_SkillSelect.EffectSelect, false, false, true, false, false));
        }
        private void Del1(SkillButton Mybutton)
        {
            switch(Mybutton)
            {
                case SkillButton _ when Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_0:
                    this.sel_AP = 0;
                    break;
                case SkillButton _ when Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_1:
                    this.sel_AP = 1;
                    break;
                case SkillButton _ when Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_2:
                    this.sel_AP = 2;
                    break;
                case SkillButton _ when Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_BombClown_DropSkill_Sel_3plus:
                    this.sel_AP = 3;
                    break;
            }
            BattleSystem.DelayInput(this.Del2());
        }
        private IEnumerator Del2()
        {
            yield return new WaitForFixedUpdate();
            List<Skill> list = new List<Skill>();
            list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
            List<Skill> skills2 = new List<Skill>();
            int num = 0;
            while (num < 1 && list.Count > num + Choose_Count)
            {
                skills2.Add(list[num + Choose_Count]);
                num++;
            }
            if (skills2.Count == 0)
            {
                this.Del4();
                yield return null;
            }
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills2, Del3, ScriptLocalization.System_SkillSelect.Next1SKillView));
        }
        private void Del3(SkillButton Mybutton)
        {
            if (sel_AP == -1)
            {
                return;
            }
            bool flag = false;
            if (sel_AP == 3)
            {
                if (Mybutton.Myskill.AP >= 3)
                {
                    flag = true;
                }
            }
            else if (Mybutton.Myskill.AP == sel_AP)
            {
                flag = true;
            }
            if (flag)
            {
                True_Num++;
                MasterAudio.PlaySound("SilverStein_Flear");
            }
            else
            {
                MasterAudio.PlaySound("BombClown_0");
            }
            Choose_Count++;
            if (Choose_Count < 3)
            {
                this.Del();
            }
            else
            {
                this.Del4();
            }
        }
        private void Del4()
        {
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(this.Del5),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            new WaitForSecondsRealtime(0.1f);
            if (True_Num > 0)
            {
                BattleSystem.DelayInput(Draw());
                new WaitForSecondsRealtime(0.1f);
                if (True_Num > 1)
                {
                    BattleSystem.DelayInput(BuffAdd(Target));
                    if (True_Num > 2)
                    {
                        BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck,
                          new SkillButton.SkillClickDel(this.Del6), ScriptLocalization.System_SkillSelect.DrawSkill, false, true, true, false, true));
                    }
                }
            }
        }
        private void Del5(SkillButton Mybutton)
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
            if (Mybutton.Myskill.Master == this.BChar)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
        public void Del6(SkillButton Mybutton)
        {
            Mybutton.Myskill._AP = 0;
            Mybutton.Myskill.Master.MyTeam.ForceDraw(Mybutton.Myskill);
        }
        private IEnumerator Draw()
        {
            yield return null;
            //if (this.BChar.BuffFind("B_Cirno_Explorer_0"))
            //{
            //    this.BChar.BuffReturn("B_Cirno_Explorer_0").SelfStackDestroy();
                BattleSystem.instance.AllyTeam.Draw(1);
            //}
            yield break;
        }
        public IEnumerator BuffAdd(BattleChar target)
        {
            yield return null;
            if (this.BChar.BuffFind("B_Cirno_Explorer_0"))
            {
                target.BuffAdd("B_Cirno_Explorer_1", this.BChar);
            }
            yield break;
        }
        private BattleChar Target;
        private int sel_AP = -1;
        private int Choose_Count = 0;
        private int True_Num = 0;
    }
}