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
    /// 赝品-龙星匕首
    /// 成功闪避后反击攻击者（50%攻击力）。
    /// -仿照着真品-龙星匕首做出的赝品。虽然是赝品，但也拥有着与真品相媲美的质量。
    /// </summary>
    public class HoanMeirin_DragonStarKnife : EquipBase, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 10;
            this.PlusStat.dod = 10f;
            this.PlusStat.cri = 10f;
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar && SP.SkillData.IsDamage && !SP.UseStatus.IsDead && !SP.UseStatus.Info.Ally)
            {
                BattleSystem.DelayInput(this.Plushit(SP.UseStatus, this.BChar));
            }
        }
        public IEnumerator Plushit(BattleChar hit, BattleChar user)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_Knife", user, user.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            yield return new WaitForSecondsRealtime(0.1f);
            if (!hit.IsDead && !hit.Dummy && !hit.Info.Ally)
            {
                user.ParticleOut(skill, hit);
            }
            yield break;
        }
    }
}