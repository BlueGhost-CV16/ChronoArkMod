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
using Spine;
namespace Youmu
{
    public class B_Youmu_R_1:Buff, IP_SkillUse_User
    {
        private int InitActionNum;
        private int CountDown = 2;
        public List<string> SC = new List<string>
        {
            "S_Youmu_Ex_2",
            "S_Youmu_Ex_3",
            "S_Youmu_Ex_5",
            "S_Youmu_Ex_7",
            "S_Youmu_Ex_8_0","S_Youmu_Ex_8_1",
            "S_Youmu_Ex_9",
            "S_Youmu_Ex_10",
            "S_Youmu_Ex_R_1",
            "S_Youmu_Ex_R_2",
            "S_Youmu_Ex_R_3"
        };
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended().Replace("&a", CountDown.ToString());
            }
            return base.DescExtended().Replace("&a", "2");
        }
        public override void Init()
        {
            this.NoShowTimeNum_Tooltip = true;
            if (BattleSystem.instance != null)
            {
                InitActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;
                CountDown = 2;
            }
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12 && BattleSystem.instance != null)
            {
                this.Fixed_count = 0;
                if (!(BattleSystem.instance != null))
                {
                    return;
                }
                if (InitActionNum != BattleSystem.instance.AllyTeam.TurnActionNum)
                {
                    CountDown--;
                    InitActionNum = BattleSystem.instance.AllyTeam.TurnActionNum;
                }
                if (CountDown == 0)
                {
                    SelfDestroy();
                }
            }
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            bool isSC = false;
            bool iskey = false;
            foreach (Skill_Extended key in SkillD.AllExtendeds)
            {
                foreach (string item in SC)
                {
                    if (key.Name == item)
                    {
                        isSC = true;
                        break;
                    }
                }
                if (key.Name == "SE_Youmu_R_1")
                {
                    iskey = true;
                    break;
                }
            }
            if (SkillD.Master == BChar && !isSC && !iskey)
            {
                BattleSystem.DelayInput(Delay(SkillD, Targets));
            }
        }
        public IEnumerator Delay(Skill SkillD, List<BattleChar> Targets)
        {
            Skill skill2 = SkillD.CloneSkill(Perfect: true, BChar);
            skill2.isExcept = true;
            skill2.Counting = 1;
            skill2.ExtendedAdd("SE_Youmu_R_1");
            yield return new WaitForSecondsRealtime(0.1f);
            if (Targets != null && Targets.Count != 0)
            {
                yield return BattleSystem.instance.ForceAction(skill2, Targets[0], UseButton: false, Debuff: false, Quick: true);
            }
            else
            {
                yield return BattleSystem.instance.SkillRandomUseIenum(BChar, skill2, Debuff: false, Quick: true, UseButton: false);
            }
        }
    }
}