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
	/// 再迷「幻想乡的黄泉归」
	/// </summary>
    public class S_Yuyuko_4:Skill_Extended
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
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //List<BattleEnemy> list = new List<BattleEnemy>();
            //foreach (BattleEnemy battleEnemy in this.BChar.BattleInfo.EnemyList)
            //{
            //    if (battleEnemy.Info.KeyData == "Enemy_Yuyuko_Ghost")
            //    {
            //        list.Add(battleEnemy);
            //    }
            //}
            //if (BattleSystem.instance.EnemyTeam.AliveChars.Count < 4)
            //{
                BattleSystem.DelayInputAfter(EX_ability_Youmu.CreateNewGhost());
                if (BattleEvent_Yuyuko.LunaticMode)
                {
                    BattleSystem.DelayInputAfter(EX_ability_Youmu.CreateNewGhost());
                }
            //}
            //else if (BattleSystem.instance.EnemyTeam.AliveChars.Count < 5)
            //{
            //    BattleSystem.DelayInputAfter(EX_ability_Youmu.CreateNewGhost());
            //    Debug.Log("超过上限，无法继续召唤");
            //}
        }
        public B_Yuyuko_P _MainP;
    }
}