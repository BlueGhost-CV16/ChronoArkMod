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
	/// 镰刃斩击
	/// 距离4-6（？）：重复释放1次。
	/// </summary>
    public class S_Komachi_0 : Skill_Extended_Komachi
    {
        bool Distance_Record = false;
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 4;
            base.Distance_Right = 6;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Counting = base.Distance_Changed ? 1 : 0;
            //if (base.Distance_Changed)
            //{
            //    this.Counting = 1;
            //}
            //else
            //{
            //    this.Counting = 0;
            //}
        }
        public override void SkillUseHand(BattleChar Target)
        {
            base.SkillUseHand(Target);
            if (base.Distance_Changed)
            {
                Target.BuffAdd_Komachi(this.BChar);
                Distance_Record = true;
                //BattleSystem.DelayInput(this.PlusAttack(Targets[0]));
            }
            else
            {
                Distance_Record = false;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.Distance_Record)
            {
                Skill skill = Skill.TempSkill("S_Komachi_0", this.BChar, this.BChar.MyTeam);
                skill.isExcept = true;
                skill.AutoDelete = 1;
                BattleSystem.instance.AllyTeam.Add(skill, true);
                //BattleSystem.DelayInput(this.PlusAttack(Targets[0]));
            }
        }
        //public IEnumerator PlusAttack(BattleChar hit)
        //{
        //    yield return new WaitForSecondsRealtime(0.3f);
        //    //Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_10, this.BChar, this.BChar.MyTeam);
        //    if (this.BChar != null && !this.BChar.Dummy && !this.BChar.IsDead)
        //    {
        //        if (!hit.IsDead)
        //        {
        //            this.BChar.ParticleOut(this.MySkill, this.MySkill, hit);
        //        }
        //        else if (BattleSystem.instance.EnemyList.Count > 0)
        //        {
        //            this.BChar.ParticleOut(this.MySkill, this.MySkill, this.BChar.BattleInfo.EnemyList.Random(this.BChar.GetRandomClass().Main));
        //        }
        //    }
        //    yield break;
        //}
    }
}