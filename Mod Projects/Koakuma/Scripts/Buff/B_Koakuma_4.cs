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
using System.Security.Cryptography;
using System.Net;
namespace Koakuma
{
    /// <summary>
    /// 魔力聚焦
    /// 友军每当敌人瞄准友军时，魔力1：抢先在敌人行动前进行治疗，恢复被指向的友军&a（50%治疗力）点体力值。
    /// </summary>
    public class B_Koakuma_4 : Buff, IP_TargetedAlly
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(this.BChar.GetStat.reg * 0.6)).ToString());
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            foreach (BattleChar b in SaveTargets)
            {
                if (b.Info.Ally && b.HP < b.Recovery && this.BChar.MagicPower_Change(-2))
                {
                    b.Heal(this.BChar, 60, 0, 0);
                }
            }
            yield break;
        }
    }
}