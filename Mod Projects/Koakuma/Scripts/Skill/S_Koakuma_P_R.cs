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
namespace Koakuma
{
    /// <summary>
    /// 「青金石之书」
    /// 无法使用。
    /// 这个技能在手中时，揭露所有进入手中的魔法书的真名，并使X回合后弃牌的回合计数减少1。
    /// <color=#919191>这本书拒绝了你的阅读。</color>
    /// </summary>
    public class S_Koakuma_P_R : Skill_Extended_MagicBook, IP_Draw
    {
        public bool Change_Check()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if ((battleChar.Info.KeyData == "Patchouli" &&
                  (battleChar.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_Patchouli_10") ||
                  battleChar.Info.BasicSkill.SkillInfo.KeyID == "S_Patchouli_10")) ||
                  (battleChar.Info.KeyData == "PatchouliKnowledge"))
                {
                    Change = true;
                    Debug.Log("找到帕秋莉");
                    break;
                }
            }
            if (CustomMethods.MagicBook_Name_Used.Count >= 13)
            {
                Change = true;
            }
            return Change;
        }
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null && Change_Check())
            {
                return base.DescExtended(desc).Replace("&a", CustomMethods.KoakumaLanguage("Battle/Description/S_Koakuma_P_R_0"));
            }
            else
            {
                return base.DescExtended(desc).Replace("&a", CustomMethods.KoakumaLanguage("Battle/Description/S_Koakuma_P_R"));
            }
        }
        public override bool Terms()
        {
            return base.Terms() && false;
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (!Drawskill.Master.IsLucyNoC && Drawskill != this.MySkill && Drawskill.MySkill.KeyID != "S_Koakuma_P")
            {
                foreach (Skill_Extended extended in Drawskill.AllExtendeds)
                {
                    if (extended is Skill_Extended_MagicBook)
                    {
                        if (!(extended as Skill_Extended_MagicBook).Koakuma_Named)
                        {
                            (extended as Skill_Extended_MagicBook)._KoakumaNamed();
                        }
                        if (this.MySkill.AutoDelete == 1)
                        {
                            this.MySkill.Delete();
                        }
                        else
                        {
                            this.MySkill.AutoDelete--;
                        }
                        break;
                    }
                }
            }
            yield return new WaitForFixedUpdate();
        }
        public override void KoakumaNamed()
        {
            base.KoakumaNamed();
            if (Change_Check())
            {
                this.MySkill.Except_Koakuma();
                BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_P_R_0", this.BChar, this.BChar.MyTeam), true);
            }
        }
        public bool Change = false;
    }
}