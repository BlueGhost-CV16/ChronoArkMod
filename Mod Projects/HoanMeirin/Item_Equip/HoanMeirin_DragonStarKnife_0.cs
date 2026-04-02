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
	/// 真品-龙星匕首
	/// 成功闪避后以60%攻击力反击攻击者并给予敌人命中率降低10%（<sprite=0>150%）的[散星]减益，持续4回合，最多叠加3层。
	/// -真品龙星匕首，镶嵌着金色五角星的匕首，散发出神秘的色泽，拥有一击必杀的力量。
	/// </summary>
    public class HoanMeirin_DragonStarKnife_0:EquipBase, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 15;
            this.PlusStat.dod = 20f;
            this.PlusStat.cri = 20f;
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
            Skill skill = Skill.TempSkill("S_HoanMeirin_Knife_0", user, user.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            yield return new WaitForSecondsRealtime(0.1f);
            if (!hit.IsDead && !hit.Dummy && !hit.Info.Ally)
            {
                user.ParticleOut(skill, hit);
                //hit.BuffAdd("B_HoanMeirin_Knife", user);
            }
            yield break;
        }
    }
}