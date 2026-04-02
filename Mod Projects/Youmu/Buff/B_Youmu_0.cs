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
	/// 肘击
	/// 叠到2层时，如果手中没有拔刀术，将一张拔刀术加入手牌并解除此buff。
	/// </summary>
    public class B_Youmu_0 : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            int num = 0;
            if (this.StackNum == 2)
            {
                foreach (Skill item in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (item.MySkill.KeyID == "S_Youmu_Ex_0")
                    {
                        num = 1;
                    }
                }
                if (num == 0)
                {
                    BattleSystem.DelayInput(Ienum());
                }
                this.SelfDestroy();
            }
        }
        public IEnumerator Ienum()
        {
            Skill skill = Skill.TempSkill("S_Youmu_Ex_0", this.BChar, null);
            if (this.BChar.BuffFind("B_Youmu_2_S"))
            {
                this.BChar.BuffReturn("B_Youmu_2_S").SelfStackDestroy();
                Skill_Extended skill_Extended = new Skill_Extended
                {
                    APChange = -1
                };
                skill.ExtendedAdd(skill_Extended);
            }
            BattleSystem.instance.AllyTeam.Add(skill, true);
            yield return null;
            yield break;
        }
    }
}