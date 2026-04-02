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
using NLog.Targets;
namespace Mokou
{
	/// <summary>
	/// 绀珠之药
	/// 瓶子中装着不明颜色的药水，据说喝下只会就可以预见未来，规避死亡的结局。
	/// </summary>
    public class Mokou_Legacy:PassiveItemBase, IP_BattleStart_Ones, IP_DamageTake//, IP_PlayerTurn, IP_DamageTakeFinalOnlyHP
    {
        public override void Init()
        {
            base.Init();
            this.MyItem.IsUseStack = true;
            this.MyItem.UseStackNum = 4;
            this.NoActiveBattleend = true;
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.MyItem.IsUseStack = true;
            this.MyItem.UseStackNum = 4;
            this.NoActiveBattleend = true;
        }
        //public void Turn()
        //{
        //    this.MyItem.IsUseStack = true;
        //    this.NoActiveBattleend = true;
        //    base.Deactiveitem = false;
        //}
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false,
          bool NOEFFECT = false, BattleChar Target = null)
        {
            if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy") != null)
            {
                if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum > 0 && Target.BuffFind(GDEItemKeys.Buff_B_Neardeath, false) &&
                  !Target.BuffFind("B_Mokou_Legacy", false))
                {
                    PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum -= 1;
                    base.ShinyEffect();
                    resist = true;
                    Target.Heal(Target, (1 - Target.HP), false, true, null);
                    Target.BuffAdd("B_Mokou_Legacy", Target);
                }
            }
            if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum == 0)
            {
                base.Deactiveitem = true;
            }
        }
        //public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        //{
        //    if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy") != null)
        //    {
        //        if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum > 0 && Target.BuffFind(GDEItemKeys.Buff_B_Neardeath, false))
        //        {
        //            PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum -= 1;
        //            base.ShinyEffect();
        //            resist = true;
        //            Target.Heal(Target, (Target.Info.get_stat.maxhp / 2 - Target.HP), false, true, null);
        //        }
        //    }
        //    if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == "Mokou_Legacy").UseStackNum == 0)
        //    {
        //        base.Deactiveitem = true;
        //    }
        //}
    }
}