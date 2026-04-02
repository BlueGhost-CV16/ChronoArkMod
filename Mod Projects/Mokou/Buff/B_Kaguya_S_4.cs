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
namespace Mokou
{
	/// <summary>
	/// 伤害统计
	/// </summary>
    public class B_Kaguya_S_4:Buff, IP_TurnEnd, IP_TurnEndButtonEnemy ,IP_DamageTake //,IP_HPChange1
    {
        public override void Init()
        {
            base.Init();
        }
        //public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
        //{
        //    if (!Healed && NewHPNum < PreHPNum)
        //    {
        //        Dmg_num += PreHPNum - NewHPNum;
        //    }
        //}
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            Dmg_num += Dmg;
        }
        public void TurnEndButtonEnemy()
        {
            //Debug.Log("按下回合结束");
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill.MySkill.KeyID == "S_Kaguya_4_S")
                {
                    //Debug.Log("手中持有难题");
                    EX_ability_Mokou.Turn_ChackConundrum(3, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
                    break;
                }
            }
        }
        public void TurnEnd()
        {
            Dmg_num = 0;
        }
        public int Dmg_num = 0;
    }
}