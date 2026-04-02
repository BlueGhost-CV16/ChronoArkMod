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
using System.Windows.Forms;
namespace Koakuma
{
    /// <summary>
    /// 亡灵之书
    /// </summary>
    public class B_Koakuma_GhostBook_Ally_P : Buff, IP_Dead
    {
        public void Dead()
        {
            if (this.BChar as BattleAlly != null)
            {
                BattleSystem.instance.StartCoroutine(this.RemoveUI());
            }
        }
        public IEnumerator RemoveUI()
        {
            yield return new WaitForSeconds(1f);
            BattleAlly ally = this.BChar as BattleAlly;
            if (ally != null)
            {
                AllySummon.RemoveAlly(ally);
            }
            yield break;
        }
    }
}