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
namespace Mokou
{
    public class B_Kaguya_MokouMode : Buff, IP_PlayerTurn//, IP_BattleStart_Ones, IP_BattleEnd
    {
        public override void Init()
        {
            base.Init();
            turn1 = 0;
            battle_start = 0;
        }
        public void Turn()
        {
            if (turn1 >= 5) 
            {
                if (this.BChar.BuffFind("B_Mokou_0", false))
                {
                    this.BChar.BuffReturn("B_Mokou_0", false).SelfStackDestroy();
                }
                turn1 = 0;
            }
            else
            {
                turn1 += 1;
            }
            if (battle_start == 0)
            {
                BattleSystem.DelayInput(this.Start1());
                battle_start += 1;
            }
        }
        //public void BattleEnd()
        //{
        //    this.BChar.Info.Equip[this.BChar.Info.Equip.Count - 1] = null;
        //    this.BChar.Info.Equip.RemoveAt(this.BChar.Info.Equip.Count - 1);
        //}
        //public void BattleStart(BattleSystem Ins)
        //{
        //    Item_Equip item_Equip = (Item_Equip)ItemBase.GetItem("Mokou_Plume");
        //    this.BChar.Info.Equip.Add(item_Equip);
        //}
        public IEnumerator Start1()
        {
            List<Skill> skills = new List<Skill>
            {
                Skill.TempSkill("S_Mokou_R_2", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Mokou_R_3", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Mokou_R_4", this.BChar, this.BChar.MyTeam)
            };
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills, new SkillButton.SkillClickDel(this.Del),
              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Choose1"), false, true, true, false, true));
            yield break;
        }
        public void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Mokou_R_1", this.BChar, this.BChar.MyTeam), true);
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, true);
        }
        public int turn1 = 0;
        public int battle_start = 0;
    }
}