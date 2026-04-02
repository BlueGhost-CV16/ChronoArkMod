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
namespace Koakuma
{
    /// <summary>
    /// 亡灵之书
    /// 下一个使用的技能伤害量、恢复量增加30%。
    /// </summary>
    public class Ex_Koakuma_GhostBook : BuffSkillExHand
    {
        public override void Init()
        {
            base.Init();
            this.PlusSkillPerFinal.Damage = 30;
            this.PlusSkillPerFinal.Heal = 30;
        }
        public override void SkillUseHand(BattleChar Target)
        {
            base.SkillUseHand(Target);
            this.flag = true;
            BattleSystem.DelayInput(this.Del());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (!this.flag)
            {
                this.PlusSkillPerFinal.Damage = 0;
                this.PlusSkillPerFinal.Heal = 0;
            }
        }
        public IEnumerator Del()
        {
            this.MainBuff.SelfDestroy(false);
            yield break;
        }
        private bool flag;
    }
}