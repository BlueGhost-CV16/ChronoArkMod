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
namespace AkiSister
{
    /// <summary>
    /// 秋色
    /// 使用带有X回合后弃牌的技能时，受到&a的&b（20%治疗力）点治疗。
    /// </summary>
    public class B_AkiMinoriko_5_S : Buff, IP_SkillUse_User
    {
        public override string DescExtended()
        {
            string text = base.DescExtended();
            if (BattleSystem.instance == null)
            {
                text = text.Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.10f)).ToString())
                  .Replace("&c", AkiSister_ModDefinition.AkiSister_LangSystemDB("Buff/Self"))
                  .Replace("&d", "20%");
            }
            else if (this.Usestate_L.BuffFind("B_AkiMinoriko_R_1_S"))
            {
                text = text.Replace("&a", this.Usestate_L.Info.Name).Replace("&b", ((int)(this.Usestate_L.Info.get_stat.reg * 0.10f)).ToString())
                  .Replace("&c", AkiSister_ModDefinition.AkiSister_LangSystemDB("Buff/Allally"))
                  .Replace("&d", "10%");
            }
            else
            {
                if (base.Usestate_L != null && !base.Usestate_L.IsDead)
                {
                    text = text.Replace("&a", this.Usestate_L.Info.Name).Replace("&b", ((int)(this.Usestate_L.Info.get_stat.reg * 0.20f)).ToString());
                }
                else
                {
                    text = text.Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.20f)).ToString());
                }
                text = text.Replace("&c", AkiSister_ModDefinition.AkiSister_LangSystemDB("Buff/Self")).Replace("&d", "20%");
            }
            return text;
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (SkillD.AutoDelete != 0 && !this.Usestate_L.IsDead)
            {
                if (this.Usestate_L.BuffFind("B_AkiMinoriko_R_1_S"))
                {
                    foreach (BattleChar b in BattleSystem.instance.AllyList)
                    {
                        b.Heal(Usestate_L, this.Usestate_L.Info.get_stat.reg * 0.10f, this.Usestate_L.GetCri(this.BChar));
                    }
                }
                else
                {
                    this.BChar.Heal(Usestate_L, this.Usestate_L.Info.get_stat.reg * 0.20f, this.Usestate_L.GetCri(this.BChar));
                }
            }
        }
    }
}