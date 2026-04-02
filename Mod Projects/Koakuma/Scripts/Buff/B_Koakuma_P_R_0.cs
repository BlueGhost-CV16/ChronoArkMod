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
    /// 青金石的幻想图书馆
    /// 揭露所有进入手中的<sprite name=\"Koakuma_MagicBook\"><color=#4876FF>魔法书</color>的真名。
    /// </summary>
    public class B_Koakuma_P_R_0 : Buff, IP_Draw
    {
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (!Drawskill.Master.IsLucyNoC && Drawskill.MySkill.KeyID != "S_Koakuma_P")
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