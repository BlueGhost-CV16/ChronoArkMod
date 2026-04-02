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
	/// 难题未完成
	/// 下一个回合开始时，随机丢弃1张手牌，法力值减少1点。
	/// </summary>
    public class B_Kaguya_LucyD_2_Bad: Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            int num = 0;
            List<Skill> list = new List<Skill>();
            list.AddRange(this.BChar.MyTeam.Skills);
            num = UnityEngine.Random.Range(0, list.Count-1);
            list[num].Delete(false);
            BattleSystem.instance.AllyTeam.AP -= 1;
            base.SelfDestroy(false);
        }
    }
}