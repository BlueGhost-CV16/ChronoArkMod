using ChronoArkMod;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HoanMeirin
{
    public static class CustomMethods
    {
        [Description("将技能洗回牌库底 但是 放逐技能依然被放逐或者，canExceptBack = true，则放逐技能也回牌库。")]
        public static IEnumerator I_SkillBackToDeck(Skill skill, int index = -1, bool canExceptBack = false)
        {
            if (skill == null || (Object)(object)BattleSystem.instance == (Object)null || BattleSystem.instance.AllyTeam == null)
            {
                yield break;
            }
            if (skill.GetIsSkillinHand)
            {
                if ((Object)(object)skill.MyButton == (Object)null || skill.MyButton.IsNowCasting)
                {
                    yield break;
                }
                BattleTeam allyTeam = BattleSystem.instance.AllyTeam;
                for (int i = 0; i < allyTeam.Skills.Count; i++)
                {
                    if (allyTeam.Skills[i] == skill)
                    {
                        if (!canExceptBack && skill.isExcept)
                        {
                            allyTeam.Skills[i].Except();
                            BattleSystem.instance.ActWindow.Window.GetSkillData(allyTeam);
                            yield return BattleSystem.instance.ActWindow.Window.SkillInstantiate(allyTeam, itsdraw: false);
                            yield break;
                        }
                        allyTeam.Skills.RemoveAt(i);
                        break;
                    }
                }
                Animator mainAni = skill.MyButton.MainAni;
                if (mainAni != null)
                {
                    mainAni.Play("SkillButton_WasteByother");
                }
                if (!skill.isExcept || canExceptBack)
                {
                    BattleSystem.instance.ActWindow.Skillwin.WasteLightMove(skill.MyButton.MainButton.Trashbutton.transform, skill.MyButton.Myskill);
                    if (index < 0)
                    {
                        allyTeam.Skills_Deck.Add(skill.ExtendedDelete());
                    }
                    else
                    {
                        allyTeam.Skills_Deck.Insert(index, skill.ExtendedDelete());
                    }
                    yield return (object)new WaitForSeconds(0.33f);
                    allyTeam.DeckInputAni(skill);
                }
                yield return (object)new WaitForSeconds(0.33f);
                BattleSystem.instance.ActWindow.Window.GetSkillData(allyTeam);
                yield return BattleSystem.instance.ActWindow.Window.SkillInstantiate(allyTeam, itsdraw: false);
            }
            else
            {
                yield return BattleSystem.instance.AllyTeam._UsedDeckToDeck(skill);
            }
        }
        [Description("红美铃的被动追击-连环击")]
        public static IEnumerator Passive_Plushit(BattleChar hit, BattleChar user)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_P", user, user.MyTeam);
            Skill_Extended skill_Extended = new Skill_Extended();
            int num = (int)(user.GetStat.cri / 10 + (user.GetStat.PerfectDodge ? 100 : user.GetStat.dod) / 5);
            skill_Extended.PlusSkillPerStat.Damage = num > 0 ? num : 0;
            if (user.BuffFind("B_HoanMeirin_9_T"))
            {
                skill_Extended.PlusSkillStat.hit += 100f;
                //skill_Extended.PlusSkillStat.cri += 100f;
                skill_Extended.Fatal = true;
            }
            skill.ExtendedAdd(skill_Extended);
            skill.PlusHit = true;
            skill.FreeUse = true;
            //skill.NoAttackTimeWait = true;
            yield return new WaitForSecondsRealtime(0.05f);
            if (!hit.IsDead && !hit.Dummy && !hit.Info.Ally)
            {
                user.ParticleOut(skill, hit);
            }
            yield break;
        }
    }
}
