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
    /// 水形太极拳
    /// 倒计时期间，向所有友军施加霸体，并且倒计时期间每次敌人的行动倒计时归0时，使X增加1。
    /// 倒计时结束时，根据X的大小依次实现效果：
    /// 1及以上：向自身施加X层以柔克刚（暴击率+10%，暴击伤害+10%，1/5，3t）。
    /// 2及以上：对所有倒计时期间行动过的敌人进行一次&a点伤害的追加攻击（100%攻击力）。
    /// 3及以上：激活手中从上到下X个不同技能的蓄势。
    /// 4及以上：将一张华符「彩光莲华掌」加入手中，附带放逐。
    /// 蓄势：解除蓄势，并使X增加1。
    /// 当前的X值为：&a
    /// </summary>
    public class S_HoanMeirin_R_2 : Skill_Extended_HoanMeirin, IP_SkillCastingStart, IP_SkillCastingQuit
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
            this.CanUseStun = true;
            this.countedskill = new List<CastingSkill>();
            //this.countbchar = new List<BattleChar>();
        }
        public override void HandInit()
        {
            base.HandInit();
            this.countedskill = new List<CastingSkill>();
            //this.countbchar = new List<BattleChar>();
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)this.BChar.Info.get_stat.atk).ToString()).
              Replace("&b", this.Count_Num.ToString());
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.MySkill.IsNowCounting)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    foreach (CastingSkill castingSkill in (battleChar as BattleEnemy).SkillQueue)
                    {
                        if (castingSkill.CastSpeed == 0 && !this.countedskill.Contains(castingSkill))
                        {
                            this.countedskill.Add(castingSkill);
                            //if (!this.countbchar.Contains(battleChar))
                            //{
                            //    this.countbchar.Add(battleChar);
                            //}
                            this.Count_Num++;
                            //Debug.Log("敌人行动");
                            //this.Attack(battleChar);
                        }
                    }
                }
            }
        }
        public void SkillCasting(CastingSkill ThisSkill)
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                battleChar.BuffAdd("B_HoanMeirin_R_2_0_S", this.BChar);
            }
        }
        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            BattleSystem.DelayInputAfter(Del(ThisSkill));
        }
        private IEnumerator Del(CastingSkill ThisSkill)
        {
            yield return new WaitForFixedUpdate();
            if (BattleSystem.instance.CastSkills.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_R_2") ||
              BattleSystem.instance.SaveSkill.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_R_2"))
            {
                yield break;
            }
            foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                aliveChar.BuffRemove("B_HoanMeirin_R_2_0_S", BChar);
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                battleChar.BuffRemove(GDEItemKeys.Buff_B_Momori_8);
            }
            if (Count_Num > 0)
            {
                for (int i = 0; i < Count_Num; i++)
                {
                    //Debug.Log("添加爆伤");
                    this.BChar.BuffAdd("B_HoanMeirin_R_2_S", this.BChar);
                }
                if (Count_Num > 1)
                {
                    for (int i = 0; i < Count_Num; i++)
                    {
                        this.Attack(BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main));
                    }
                    if (Count_Num > 2)
                    {
                        int num = Count_Num;
                        foreach (Skill skill in this.BChar.MyTeam.Skills)
                        {
                            //Debug.Log(skill.MySkill.Name);
                            foreach (Skill_Extended skill_Extended in skill.AllExtendeds)
                            {
                                if (skill_Extended is Skill_Extended_HoanMeirin)
                                {
                                    Skill_Extended_HoanMeirin SE = skill_Extended as Skill_Extended_HoanMeirin;
                                    if (!SE.HoanMeirin_Charged)
                                    {
                                        SE._HoanMeirinCharged();
                                        num--;
                                        break;
                                    }
                                }
                            }
                            if (num <= 0)
                            {
                                break;
                            }
                        }
                        if (Count_Num > 3)
                        {
                            Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_R_2", this.BChar, null);
                            skill.isExcept = true;
                            this.BChar.MyTeam.Add(skill, true);
                        }
                    }
                }
            }
        }
        public void Attack(BattleChar battleChar)
        {
            try
            {
                Skill skill = Skill.TempSkill("S_HoanMeirin_4_0", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                skill.FreeUse = true;
                if (!battleChar.IsDead)
                {
                    this.BChar.ParticleOut(skill, battleChar);
                }
                else
                {
                    if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
                    {
                        this.BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random<BattleChar>());
                    }
                }
            }
            catch
            {
            }
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            base.HoanMeirin_Charged = false;
            this.SkillParticleOff();
            Count_Num++;
        }
        private int Count_Num = 0;
        //private List<BattleChar> countbchar = new List<BattleChar>();
        private List<CastingSkill> countedskill = new List<CastingSkill>();
    }
}