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
using BasicMethods;
namespace Komachi
{
    /// <summary>
    /// 镰符「催命体验版」
    /// 将该技能的倒计时调整至当前的距离。
    /// 此技能倒计时期间，额外视为处于该技能倒计时的距离。
    /// 自身使用手中的技能命中敌人后，使该技能的倒计时减少1点并额外对其追加释放1次没有倒计时的镰符「催命体验版」。
    /// </summary>
    public class S_Komachi_2 : Skill_Extended_Komachi, IP_SkillCastingStart, IP_SkillUse_Team_Target
    {
        public override void Init()
        {
            base.Init();
            //this.OnePassive = true;
            this.CountingExtedned = true;
            Distance_Named = false;
            //this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_WitchBoss_Ex_0).Particle_Path;
        }
        private int This_counting
        {
            get
            {
                int num = this.MySkill._Counting;
                foreach (Skill_Extended skill_Extended in this.MySkill.AllExtendeds)
                {
                    num += skill_Extended.Counting;
                }
                return num;
            }
        }
        public void SkillCasting(CastingSkill ThisSkill)
        {
            int num = MainP.Distance_Max() - This_counting;
            foreach (CastingSkill castingSkill in BattleSystem.instance.CastSkills)
            {
                if (castingSkill.skill == this.MySkill)
                {
                    castingSkill.CastButton.CountingLeft += num;
                    break;
                }
            }
        }
        public void SkillUseTeam_Target(Skill skill, List<BattleChar> Targets)
        {
            if (this.MySkill.IsNowCasting && skill.Master == this.BChar && !skill.FreeUse && !Targets[0].Info.Ally && skill != this.MySkill)
            {
                //PlusHit = true;
                BattleSystem.DelayInput(this.Plus_Hit(Targets[0]));
            }
        }
        IEnumerator Plus_Hit(BattleChar battleChar)
        {
            List<CastingSkill> removeList = new List<CastingSkill>();
            foreach (CastingSkill castingSkill in this.MySkill.Master.GetCastingSkills())
            {
                if (castingSkill.skill == this.MySkill)
                {
                    Debug.Log("找到倒计时中的该技能，倒计时为：" + castingSkill.CastButton.CountingLeft);
                    castingSkill.CastButton.CountingLeft -= 1;
                    if (castingSkill.CastSpeed <= 0)
                    {
                        BattleSystem.instance.ActWindow.CastingWaste(castingSkill);
                        removeList.Add(castingSkill);
                        Skill skill2 = castingSkill.skill.CloneSkill(true, null, null, false);
                        skill2.Counting = -99;
                        if (castingSkill.Target != null)
                        {
                            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, castingSkill.Target, false, false, false, null));
                        }
                        else if (castingSkill.SkillTarget != null)
                        {
                            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, null, false, false, false, castingSkill.SkillTarget));
                        }
                        else
                        {
                            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, null, false, false, false, null));
                        }
                    }
                    foreach (CastingSkill castingSkill3 in removeList)
                    {
                        BattleSystem.instance.CastSkills.Remove(castingSkill3);
                        BattleSystem.instance.SaveSkill.Remove(castingSkill3);
                    }
                    Skill skill1 = Skill.TempSkill("S_Komachi_2", this.BChar, this.BChar.MyTeam);
                    skill1.PlusHit = true;
                    skill1.FreeUse = true;
                    yield return new WaitForSeconds(0.07f);
                    Debug.Log("进行1次追击！");
                    this.BChar.ParticleOut(this.MySkill, skill1, battleChar);
                }
                //break;
            }
            yield return null;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    PlusHit = false;
        //}
        //private bool PlusHit = false;
    }
}