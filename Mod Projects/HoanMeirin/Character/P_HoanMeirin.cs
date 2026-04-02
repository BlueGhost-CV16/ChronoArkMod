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
namespace HoanMeirin
{
    /// <summary>
    /// 红美铃
    /// Passive:
    /// 沉睡的门卫-战斗开始时，陷入沉睡（不可行动1t，受到伤害解除），并优先抽取自身一个技能。
    /// 红魔馆的门卫-每场战斗限1次，濒死状态的队友受到伤害的时候，红美铃可以代替受到伤害。
    /// 华人小姑娘-红美铃造成暴击伤害时，会进行一次（（暴击率+暴击伤害-100）/2）%攻击力的追击（不会重复触发）。
    /// </summary>
    public class P_HoanMeirin : Passive_Char, IP_SkillUseHand_Team, IP_SkillUse_Target, IP_BattleStart_Ones, IP_TurnEnd, IP_Dodge, IP_PlayerTurn//, IP_TargetedAlly
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.Limit_Time = 0;
            this.Fixed_count = 0;
            this.Skill_Used = false;
        }
        //沉睡的门卫-战斗开始时，陷入沉睡（不可行动1t，受到伤害解除），并优先抽取自身一个技能。
        private bool Skill_Used;
        //public void DrawNumChange(int DrawNum, out int OutNum)
        //{
        //    if (Skill_Used)
        //    {
        //        this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
        //    }
        //    Skill_Used = false;
        //    //if (BattleSystem.instance.TurnNum == 1)
        //    //{
        //    //    this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
        //    //    this.BChar.MyTeam.WaitCount++;
        //    //    this.BChar.MyTeam.CharacterDraw(this.BChar);
        //    //}
        //    OutNum = DrawNum;
        //}
        //public void Turn()
        //{
        //    //if (Skill_Used)
        //    //{
        //    //    this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
        //    //}
        //    //Skill_Used = false;
        //}
        public void TurnEnd()
        {
            if (Skill_Used)
            {
                if (!this.BChar.BuffFind("B_HoanMeirin_P", this.BChar))
                {
                    this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
                }
                foreach (StackBuff stackbuff in this.BChar.BuffReturn("B_HoanMeirin_P").StackInfo)
                {
                    stackbuff.RemainTime++;
                }
            }
            if (this.BChar.BuffFind("B_HoanMeirin_P", this.BChar) && this.BChar.BuffFind("B_HoanMeirin_6_T", this.BChar))
            {
                foreach (StackBuff stackbuff in this.BChar.BuffReturn("B_HoanMeirin_P").StackInfo)
                {
                    if (stackbuff.RemainTime == 1)
                    {
                        this.BChar.BuffReturn("B_HoanMeirin_6_T").SelfStackDestroy();
                        stackbuff.RemainTime++;
                    }
                }
            }
            Skill_Used = false;
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == this.BChar && skill.IsDamage)
            {
                this.Skill_Used = true;
            }
        }
        //红魔馆的门卫-每场战斗限1次，濒死状态的队友受到伤害的时候，红美铃可以代替受到伤害。
        //private bool passive;
        //public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        //{
        //    bool flag = false;
        //    for (int i = 0; i < SaveTargets.Count; i++)
        //    {
        //        if (SaveTargets[i] == this.BChar)
        //        {
        //            flag = true;
        //            break;
        //        }
        //    }
        //    if (!flag && !passive)
        //    {
        //        List<Skill> list = new List<Skill>();
        //        foreach (BattleChar battleChar in SaveTargets)
        //        {
        //            if (battleChar.HP <= 0)
        //            {
        //                list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Bodyguard, this.BChar, this.BChar.MyTeam));
        //                Extended_BodyGuard extended_BodyGuard = list[list.Count - 1].ExtendedFind("Extended_BodyGuard", true) as Extended_BodyGuard;
        //                extended_BodyGuard.Target = battleChar;
        //                extended_BodyGuard.SaveTargets = SaveTargets;
        //            }
        //        }
        //        if (list.Count != 0)
        //        {
        //            list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Bodyguard_1, this.BChar, this.BChar.MyTeam));
        //            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del), ScriptLocalization.UI_Battle_Item.BodyGuardNeck_0, false, false, true, false, true));
        //        }
        //    }
        //    yield return null;
        //    yield break;
        //}
        //public void Del(SkillButton Mybutton)
        //{
        //    if (Mybutton.Myskill.ExtendedFind("Extended_BodyGuard", true) != null)
        //    {
        //        Extended_BodyGuard extended_BodyGuard = Mybutton.Myskill.ExtendedFind("Extended_BodyGuard", true) as Extended_BodyGuard;
        //        for (int i = 0; i < extended_BodyGuard.SaveTargets.Count; i++)
        //        {
        //            if (extended_BodyGuard.SaveTargets[i] == extended_BodyGuard.Target)
        //            {
        //                extended_BodyGuard.SaveTargets[i] = this.BChar;
        //                passive = true;
        //                return;
        //            }
        //        }
        //    }
        //}
        //华人小姑娘-红美铃造成暴击伤害时，会进行一次（（暴击率+额外暴击伤害+50）/2）%攻击力的追击（不会重复触发）。
        private int Limit_Time;
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            bool Buff = false;
            foreach (BattleChar battleChar in this.BChar.MyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_HoanMeirin_9_S"))
                {
                    Buff = true;
                    break;
                }
            }
            if (!Buff && SP.SkillData.IsDamage && SP.SkillData.MySkill.KeyID != "S_HoanMeirin_P" && Cri && !hit.IsDead && Limit_Time < 20)
            {
                BattleSystem.DelayInput(CustomMethods.Passive_Plushit(hit, this.BChar));
                Limit_Time++;
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            bool Buff = false;
            foreach (BattleChar battleChar in this.BChar.MyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_HoanMeirin_9_S"))
                {
                    Buff = true;
                    break;
                }
            }
            if (Char == this.BChar && !Buff && SP.SkillData.IsDamage && !SP.UseStatus.IsDead && Limit_Time < 20)
            {
                BattleSystem.DelayInput(CustomMethods.Passive_Plushit(SP.UseStatus, this.BChar));
                Limit_Time++;
            }
        }
        private int Fixed_count;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (Limit_Time != 0)
            {
                Fixed_count++;
            }
            if (Fixed_count >= 20 && !BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On)
            {
                Fixed_count = 0;
                Limit_Time = 0;
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.Limit_Time = 0;
            this.Fixed_count = 0;
            this.Skill_Used = false;
            //this.passive = false;
            if (this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar) != null)
            {
                foreach (StackBuff stackbuff in this.BChar.BuffReturn("B_HoanMeirin_P")?.StackInfo)
                {
                    stackbuff.RemainTime++;
                }
            }
        }
        public void Turn()
        {
            if (BattleSystem.instance.TurnNum == 1)
            {
                BattleSystem.DelayInput(this.BattleStart_Draw());
                if (ModManager.IsModEnabled("IzayoiSakuya") && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "IzayoiSakuya") != null)
                {
                    BattleSystem.DelayInput(this.Sakuya_Dia());
                }
            }
        }
        private IEnumerator BattleStart_Draw()
        {
            BattleSystem.instance?.AllyTeam?.CharacterDraw(this.BChar);
            yield return null;
        }
        private IEnumerator Sakuya_Dia()
        {
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.KeyData == "IzayoiSakuya")
                {
                    yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                          ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/SakuyaDia"), false);
                    BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_HoanMeirin_P_0", battleAlly, battleAlly.MyTeam), true);
                    break;
                }
            }
        }
    }
}