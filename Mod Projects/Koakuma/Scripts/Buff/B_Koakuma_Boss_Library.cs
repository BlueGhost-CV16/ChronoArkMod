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
using UnityEngine.Rendering.PostProcessing;
namespace Koakuma
{
    /// <summary>
    /// 幻想图书馆
    /// 保护体力极限。
    /// </summary>
    public class B_Koakuma_Boss_Library : Buff, IP_HPChange1
    {
        public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
        {
            if (Char == this.BChar && Char.HP < 1)
            {
                Char.HP = 1;
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.invincibility = true;
            if (BattleSystem.instance != null)
            {
                List<CastingSkill> skill = new List<CastingSkill>();
                skill.AddRange(BattleSystem.instance.EnemyCastSkills);
                foreach (CastingSkill item in skill)
                {
                    if (item?.skill?.Master == this.BChar)
                    {
                        BattleSystem.instance?.ActWindow?.CastingWaste(item);
                        BattleSystem.instance?.EnemyCastSkills?.Remove(item);
                    }
                }
            }
        }
        public override void BuffOneAwake()
        {
            base.BuffOneAwake();
            //BattleSystem.instance.CantTurnEnd = true;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Koakuma_Boss_P_R_0") == null)
        //    {
        //        BattleChar koakuma = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Koakuma");
        //        BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_Boss_P_R_0", koakuma, BattleSystem.instance.AllyTeam), true);
        //    }
        //}
    }
}