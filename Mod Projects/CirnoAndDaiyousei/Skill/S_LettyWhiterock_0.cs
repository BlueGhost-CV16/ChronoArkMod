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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 寒符「Freezing Sun」
	/// 优先攻击最后一个出手的技能的角色（露西除外）。
	/// </summary>
    public class S_LettyWhiterock_0 : Skill_Extended, IP_TargetAI
    {
        public bool MainBuffCheck()
        {
            if (this.MainBuff == null)
            {
                this.MainBuff = (this.BChar.BuffReturn("B_LettyWhiterock_Trace", false) as B_LettyWhiterock_Trace);
            }
            return this.MainBuff != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainBuffCheck();
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
            {
                list.Add(this.MainBuff.TagetChar);
            }
            return list;
        }
        public void TargetAIPreview(BattleEnemy MyBchar)
        {
            if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
            {
                TargetSelects.OneTarget(this.MainBuff.TagetChar);
            }
        }
        public B_LettyWhiterock_Trace MainBuff;
    }
}