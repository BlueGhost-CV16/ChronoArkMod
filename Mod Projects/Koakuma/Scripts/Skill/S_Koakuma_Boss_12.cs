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
using System.Runtime.InteropServices;
using System.Web.UI;
namespace Koakuma
{
    /// <summary>
    /// 「击落苍天的附页」
    /// 使用后将我方全体血量下降为1。
    /// </summary>
    public class S_Koakuma_Boss_12 : Skill_Extended
    {
        private BV_Koakuma_Boss _MainP;
        BV_Koakuma_Boss MainP
        {
            get
            {
                if (this._MainP != null)
                {
                    return this._MainP;
                }
                if (BattleSystem.instance == null || this.BChar == null)
                {
                    return null;
                }
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() != null)
                {
                    _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                    _MainP.MainBoss = this.BChar;
                    return _MainP;
                }
                else
                {
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                    _MainP.MainBoss = this.BChar;
                }
                return null;
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in this.BChar.MyTeam.AliveChars)
            {
                BattleChar.HP /= 2;
            }
            MainP.BookAdd = true;
        }
    }
}