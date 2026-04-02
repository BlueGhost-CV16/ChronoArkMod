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
    /// 磷灰石的怠惰现象
    /// 抽取技能时，如果该增益的层数大于等于2层，则丢弃抽取的技能并解除此增益（视为通过交换丢弃）。
    /// </summary>
    public class B_Koakuma_Boss_P_4 : Buff, IP_Draw
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (base.StackNum >= 3)
            {
                Drawskill.Delete(true);
                base.SelfDestroy();
            }
            yield break;
        }
    }
}