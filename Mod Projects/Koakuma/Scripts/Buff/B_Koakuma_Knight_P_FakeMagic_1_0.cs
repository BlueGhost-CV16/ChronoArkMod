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
	/// 魔力烧灼
	/// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
	/// </summary>
    public class B_Koakuma_Knight_P_FakeMagic_1_0 : Buff, IP_SkillUse_User
    {
        bool Action = false;
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, 10 * base.Usestate_L.MagicPower_Count()))
            {
                Targets.Clear();
                Targets.Add(this.BChar);
                Action = true;
                //base.SelfDestroy(false);
            }
        }
        public override string DescExtended()
        {
            string result;
            if (BattleSystem.instance == null)
            {
                result = this.BuffData.Description.Replace("&a", "0").Replace("&b", base.Usestate_L.Info.Name);
            }
            else
            {
                result = this.BuffData.Description.Replace("&a", (10 * base.Usestate_L.MagicPower_Count()).ToString()).Replace("&b", base.Usestate_L.Info.Name);
            }
            return result;
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (Action)
            {
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffOneAwake()
        {
            base.BuffOneAwake();
            Action = false;
        }
    }
}