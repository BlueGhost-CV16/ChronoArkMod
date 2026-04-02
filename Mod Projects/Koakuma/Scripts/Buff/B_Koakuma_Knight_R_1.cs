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
using TileTypes;
namespace Koakuma
{
    /// <summary>
    /// 原初之希望
    /// 使用固定能力时，解除此增益并恢复1点费用。
    /// </summary>
    public class B_Koakuma_Knight_R_1 : Buff, IP_Draw
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffOneAwake()
        {
            base.BuffOneAwake();
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_R_1>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Knight_R_1());
                }
            }
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.Passive is P_Koakuma_GhostBook p_Koakuma_GhostBook)
                {
                    p_Koakuma_GhostBook.PassiveStatSet(p_Koakuma_GhostBook.master);
                }
            }
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (Drawskill.Master.Info.KeyData == "Koakuma_GhostBook_Ally" && Drawskill.MySkill.KeyID != "S_Koakuma_P")
            {
                foreach (Skill_Extended extended in Drawskill.AllExtendeds)
                {
                    if (extended is Skill_Extended_MagicBook)
                    {
                        if (!(extended as Skill_Extended_MagicBook).Koakuma_Named)
                        {
                            (extended as Skill_Extended_MagicBook)._KoakumaNamed();
                        }
                        break;
                    }
                }
            }
            yield return new WaitForFixedUpdate();
        }
    }
}