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
namespace Youmu
{
	/// <summary>
	/// 亡乡「亡我乡 -自尽-」
	/// 对全部的目标造成最大生命值75%的痛苦伤害（最低20点）。
	/// </summary>
    public class S_Yuyuko_0:Skill_Extended
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
            this.EnemyPreviewNoArrow = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            this.MainPCheck();
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in Targets)
            {
                //Debug.Log(battleChar);
                if (battleChar?.Info?.KeyData == "Enemy_Yuyuko_Ghost" && BattleEvent_Yuyuko.LunaticMode)
                {
                    //Debug.Log("发现友方幽灵，不伤害");
                }
                else
                {
                    //Debug.Log("发现幽幽子/调查员，造成伤害");
                    BattleSystem.DelayInput(this.Damage(battleChar));
                }
            }
        }
        public IEnumerator Damage(BattleChar battleChar)
        {
            int dmg = (int)(battleChar.Info.get_stat.maxhp * 0.85);
            if (dmg < 20)
            {
                dmg = 20;
            }
            battleChar.Damage(this.BChar, dmg, false, Pain: true, NOEFFECT: true);
            yield break;
        }
        public B_Yuyuko_P _MainP;
    }
}