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
	/// 缴械
	/// 无法减少体力极限，行动后解除。
	/// </summary>
    public class B_Komachi_1:Buff, IP_SkillUse_User_After
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -15;
            this.PlusStat.Weak = true;
        }
        public void SkillUseAfter(Skill SkillD)
        {
            BattleSystem.DelayInput(this.SkillUseAfter());
        }
        public IEnumerator SkillUseAfter()
        {
            base.SelfStackDestroy();
            yield return null;
            yield break;
        }
    }
}