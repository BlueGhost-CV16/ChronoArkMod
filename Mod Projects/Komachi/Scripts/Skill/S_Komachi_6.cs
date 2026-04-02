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
namespace Komachi
{
    /// <summary>
    /// 离魂之镰
    /// 进行X次追加攻击，造成攻击力30%的伤害。
    /// 这个技能握在手中时，敌人每次解除减益或受到超过层数上限的减益时，使X的值增加1点。
    /// 当前X的值为：&a。
    /// 距离1-3：每次追击都会向敌人施加1层减益[流离飞散的魂灵]。
    /// </summary>
    public class S_Komachi_6 : Skill_Extended_Komachi, IP_DeBuffStackDestroy_Komachi, IP_BuffAdd
    {
        public int Attack_count = 0;
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 1;
            base.Distance_Right = 3;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", Attack_count.ToString()).Replace("&b", ((int)(this.BChar.GetStat.atk * 0.3f)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Effect(Targets[0], Attack_count, base.Distance_Changed));
            Attack_count = 0;
        }
        public IEnumerator Effect(BattleChar Target, int Count, bool DebuffAdd)
        {
            yield return new WaitForSeconds(0.1f);
            for (int i = 0; i < Count; i++)
            {
                if (BattleSystem.instance.EnemyTeam.AliveChar_GetInstance().Count != 0)
                {
                    Skill skill = Skill.TempSkill("S_Komachi_6_0", this.BChar, this.BChar.MyTeam);
                    skill.PlusHit = true;
                    if (Target.IsDead && BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
                    {
                        BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main);
                        this.BChar.ParticleOut(this.MySkill, skill, battleChar);
                        if (DebuffAdd)
                        {
                            battleChar.BuffAdd("B_Komachi_6", this.BChar);
                        }
                    }
                    else
                    {
                        this.BChar.ParticleOut(this.MySkill, skill, Target);
                        if (DebuffAdd)
                        {
                            Target.BuffAdd("B_Komachi_6", this.BChar);
                        }
                    }
                }
                yield return new WaitForSeconds(0.07f);
            }
            yield break;
        }
        public void DeBuffStackDestroy(BattleChar buffMaster, Buff buff)
        {
            //if (buffMaster.Info.Ally != this.BChar.Info.Ally)
            //{
                Attack_count++;
            //}
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            Buff MainBuff = BuffTaker.BuffReturn(addedbuff.BuffData.Key);
            if (MainBuff != null && MainBuff.BuffData.Debuff && MainBuff.StackNum >= MainBuff.BuffData.MaxStack)
            {
                Attack_count++;
            }
        }
    }
}