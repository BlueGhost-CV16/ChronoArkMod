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
    /// Limit
    /// 获得此状态时，如果有下一次行动，则取消下一次行动。
    /// 受到的伤害变为0。
    /// </summary>
    public class B_Youmu_Limit : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            PlusStat.PerfectShield = true;
            if (BattleSystem.instance != null)
            {
                foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
                {
                    if (item.skill.Master == this.BChar)
                    {
                        //BattleSystem.instance.CastSkills.Remove(item);
                        BattleSystem.instance.ActWindow.CastingWaste(item);
                        BattleSystem.instance.EnemyCastSkills.Remove(item);
                        //    RemoveAll((CastingSkill a) => a.skill.MySkill.KeyID == item.skill.MySkill.KeyID);
                        break;
                    }
                }
            }
        }
        public void Turn()
        {
            this.SelfDestroy();
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            //if (!this.BChar.Info.Ally)
            //{
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
            //}
        }
    }
}