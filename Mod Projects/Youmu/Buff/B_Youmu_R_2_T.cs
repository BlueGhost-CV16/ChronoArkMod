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
using Spine;
using NLog.Targets;
namespace Youmu
{
	/// <summary>
	/// 格挡目标
	/// </summary>
    public class B_Youmu_R_2_T:Buff, IP_Hit, IP_TargetedAlly, IP_Dodge
    {
        public bool DodgeBuff;
        public bool Parred;
        public bool TurnParry;
        public override void Init()
        {
            base.Init();
            TurnParry = false;
        }
        public bool ParrySkill(Skill skill)
        {
            if ((skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
                && (skill.MySkill.KeyID == "S_Youmu_R_2" || skill.MySkill.KeyID == "S_Youmu_Ex_R_2") && skill.Master == BChar)
            {
                return true;
            }
            return false;
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.UseStatus.Info.Ally == BChar.Info.Ally)
            {
                return;
            }
            foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
            {
                if (castSkill.Usestate == BChar && (castSkill.Target == SP.UseStatus || castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
                {
                    if ((castSkill.skill.MySkill.KeyID == "S_Youmu_R_2" && this.BChar.BuffFind("B_Youmu_Ex_R_2_S")) || castSkill.skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_Ex_R_2");
                    }
                    else if (castSkill.skill.MySkill.KeyID == "S_Youmu_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_R_2");
                    }
                    else
                    {
                        MasterAudio.PlaySound("SC_Impact_04");
                    }
                    Counter(SP.UseStatus, SP, castSkill);
                    SelfDestroy();
                    return;
                }
            }
            foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
            {
                if (item.Usestate == BChar && (item.Target == SP.UseStatus || item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
                {
                    if ((item.skill.MySkill.KeyID == "S_Youmu_R_2" && this.BChar.BuffFind("B_Youmu_Ex_R_2_S")) || item.skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_Ex_R_2");
                    }
                    else if (item.skill.MySkill.KeyID == "S_Youmu_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_R_2");
                    }
                    else
                    {
                        MasterAudio.PlaySound("SC_Impact_04");
                    }
                    Counter(SP.UseStatus, SP, item);
                    SelfDestroy();
                    break;
                }
            }
        }
        public void Counter(BattleChar target, SkillParticle SP, CastingSkill CastingSkill)
        {
            BattleChar usestate = CastingSkill.Usestate;
            SP.SkillData.ExtendedAdd(new Youmu_Ex_CounterEnemy());
            GameObject gameObject = Misc.UIInst(usestate.BattleInfo.EffectViewOb);
            if (usestate.Info.Ally)
            {
                gameObject.transform.position = BChar.GetPos();
            }
            else
            {
                gameObject.transform.position = BChar.GetTopPos();
            }
            gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_Lian.Parrying);
            if (target.Info.Ally)
            {
                BattleSystem.instance.ActWindow.CastingWaste(CastingSkill);
            }
            else if (!target.Info.Ally && !target.IsDead && !TurnParry)
            {
                TurnParry = true;
                if ((CastingSkill.skill.MySkill.KeyID == "S_Youmu_R_2" && this.BChar.BuffFind("B_Youmu_Ex_R_2_S")) || CastingSkill.skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                {
                    BattleSystem.DelayInput(Effect2(SP.SkillData));
                }
                else if (CastingSkill.skill.MySkill.KeyID == "S_Youmu_R_2")
                {
                    BattleSystem.DelayInput(Effect(SP.SkillData));
                }
                BChar.BuffAdd("B_Youmu_R_2_Achieve", BChar);
                EX_ability_Youmu.SpellCardChange(1, this.BChar);
                //BChar.BuffAdd("B_Youmu_P", BChar);
                CastingSkill.skill.ExtendedAdd(new Lian_Ex_Counter());
                BattleSystem.DelayInput(Counter(CastingSkill));
                BattleSystem.DelayInputAfter(StrengthOff());
            }
        }
        public IEnumerator Effect(Skill SkillD)
        {
            MasterAudio.PlaySound("S_Youmu_R_2");
            yield return (object)new WaitForSecondsRealtime(1f);
            Skill skill = Skill.TempSkill("S_Youmu_R_2_0", this.BChar, this.BChar.MyTeam);
            skill.FreeUse = true;
            this.BChar.UseSkill(skill, SkillD.Master);
            yield return (object)new WaitForSecondsRealtime(0.2f);
        }
        public IEnumerator Effect2(Skill SkillD)
        {
            MasterAudio.PlaySound("S_Youmu_Ex_R_2");
            yield return (object)new WaitForSecondsRealtime(1f);
            //this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
            Skill skill = Skill.TempSkill("S_Youmu_Ex_R_2_0", this.BChar, this.BChar.MyTeam);
            skill.FreeUse = true;
            Skill skill2 = Skill.TempSkill("S_Youmu_Ex_R_2_1", this.BChar, this.BChar.MyTeam);
            skill2.FreeUse = true;
            for (int i = 0; i < 5; i++)
            {
                this.BChar.UseSkill(skill, SkillD.Master);
                yield return (object)new WaitForSecondsRealtime(0.2f);
            }
            yield return (object)new WaitForSecondsRealtime(1f);
            this.BChar.UseSkill(skill2, SkillD.Master);
            yield return (object)new WaitForSecondsRealtime(0.2f);
            //if (this.BChar.BuffFind("B_Youmu_SC", true))
            //{
            //    this.BChar.BuffRemove("B_Youmu_SC", true);
            //}
            yield break;
        }
        public IEnumerator StrengthOff()
        {
            yield return new WaitForSecondsRealtime(1f);
            BChar.BuffRemove("B_Youmu_R_2_S");
            //PlusStat.Strength = false;
            //PlusStat.def = 0f;
            yield return null;
            yield break;
        }
        public IEnumerator Counter(CastingSkill CastingSkill)
        {
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyCastingSkillUse(CastingSkill, Wait: false));
            BattleSystem.instance.CastSkills.Remove(CastingSkill);
            BattleSystem.instance.SaveSkill.Remove(CastingSkill);
            PlusStat.Strength = false;
            yield return null;
            yield break;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            foreach (CastingSkill castingSkill in BattleSystem.instance.CastSkills.Concat(BattleSystem.instance.SaveSkill))
            {
                if (castingSkill.Usestate == this.BChar && (castingSkill.Target == Attacker || castingSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
                {
                    skill.ExtendedAdd(new Youmu_Ex_CounterEnemy());
                    BattleSystem.DelayInputAfter(WeakEnd(skill));
                    if (!SaveTargets.Contains(this.BChar))
                    {
                        SaveTargets[0] = this.BChar;
                        BChar.BuffAdd("B_Youmu_R_2_S", Attacker);
                    }
                    break;
                }
            }
            return null;
            //foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
            //{
            //    if (!(castSkill.Usestate == BChar) || (!(castSkill.Target == Attacker) && !(castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)))
            //    {
            //        continue;
            //    }
            //    skill.ExtendedAdd(new Youmu_Ex_CounterEnemy());
            //    BattleSystem.DelayInputAfter(WeakEnd(skill));
            //    bool flag = false;
            //    for (int i = 0; i < SaveTargets.Count; i++)
            //    {
            //        if (SaveTargets[i] == BChar || SaveTargets[i] == BChar.MyLeftCharReturn() || SaveTargets[i] == BChar.MyRightCharReturn())
            //        {
            //            flag = true;
            //            break;
            //        }
            //    }
            //    if (!flag)
            //    {
            //        continue;
            //    }
            //    BChar.BuffAdd("B_Youmu_R_2_S", Attacker);
            //    //for (int j = 0; j < SaveTargets.Count; j++)
            //    //{
            //    //    if (SaveTargets[j] != BChar)
            //    //    {
            //    //        SaveTargets[j] = BChar;
            //    //        break;
            //    //    }
            //    //}
            //    return null;
            //}
            //foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
            //{
            //    if (!(item.Usestate == BChar) || (!(item.Target == Attacker) && !(item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)))
            //    {
            //        continue;
            //    }
            //    skill.ExtendedAdd(new Youmu_Ex_CounterEnemy());
            //    BattleSystem.DelayInputAfter(WeakEnd(skill));
            //    bool flag2 = false;
            //    for (int k = 0; k < SaveTargets.Count; k++)
            //    {
            //        if (SaveTargets[k] == BChar || SaveTargets[k] == BChar.MyLeftCharReturn() || SaveTargets[k] == BChar.MyRightCharReturn())
            //        {
            //            flag2 = true;
            //            break;
            //        }
            //    }
            //    if (!flag2)
            //    {
            //        continue;
            //    }
            //    BChar.BuffAdd("B_Youmu_R_2_S", Attacker);
            //    //for (int l = 0; l < SaveTargets.Count; l++)
            //    //{
            //    //    if (SaveTargets[l] != BChar)
            //    //    {
            //    //        SaveTargets[l] = BChar;
            //    //        break;
            //    //    }
            //    //}
            //    return null;
            //}
            //return null;
        }
        public IEnumerator WeakEnd(Skill Tempskill)
        {
            //Tempskill?.ExtendedDelete("Youmu_Ex_CounterEnemy");
            Tempskill?.ExtendedFind<Youmu_Ex_CounterEnemy>()?.SelfDestroy();
            yield return null;
            yield break;
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (!(Char == BChar) || SP.UseStatus.Info.Ally == BChar.Info.Ally)
            {
                return;
            }
            foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
            {
                if (castSkill.Usestate == BChar && (castSkill.Target == SP.UseStatus || castSkill.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
                {
                    if ((castSkill.skill.MySkill.KeyID == "S_Youmu_R_2" && this.BChar.BuffFind("B_Youmu_Ex_R_2_S")) || castSkill.skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_Ex_R_2");
                    }
                    else if (castSkill.skill.MySkill.KeyID == "S_Youmu_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_R_2");
                    }
                    else
                    {
                        MasterAudio.PlaySound("SC_Impact_04");
                    }
                    Counter(SP.UseStatus, SP, castSkill);
                    SelfDestroy();
                    return;
                }
            }
            foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
            {
                if (item.Usestate == BChar && (item.Target == SP.UseStatus || item.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy))
                {
                    if ((item.skill.MySkill.KeyID == "S_Youmu_R_2" && this.BChar.BuffFind("B_Youmu_Ex_R_2_S")) || item.skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_Ex_R_2");
                    }
                    else if (item.skill.MySkill.KeyID == "S_Youmu_R_2")
                    {
                        MasterAudio.PlaySound("S_Youmu_R_2");
                    }
                    else
                    {
                        MasterAudio.PlaySound("SC_Impact_04");
                    }
                    Counter(SP.UseStatus, SP, item);
                    SelfDestroy();
                    break;
                }
            }
        }
    }
}