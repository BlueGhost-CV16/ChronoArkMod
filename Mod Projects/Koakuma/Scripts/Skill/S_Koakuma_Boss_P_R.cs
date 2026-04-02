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
    /// 「贤者之石的幻想图书馆」
    /// </summary>
    public class S_Koakuma_Boss_P_R : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            base.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //Debug.Log("使用「贤者之石的幻想图书馆」");
            //Debug.Log(BattleSystem.instance.EnemyTeam.AliveChars.Count);
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                Debug.Log("遍历敌人" + battleChar?.Info?.KeyData);
                if (battleChar?.Info?.KeyData == "Koakuma_Boss")
                {
                    B_Koakuma_Boss_0 koakuma_Buff = battleChar.BuffReturn("B_Koakuma_Boss_0") as B_Koakuma_Boss_0;
                    koakuma_Buff?.MainP?.Passive_Clear();
                    koakuma_Buff?.PassiveUpdate();
                    //Debug.Log("找到小恶魔剑士");
                    BattleSystem.DelayInputAfter(BuffAdd(battleChar));
                    //battleChar.BuffAdd("B_Koakuma_Boss_Library", battleChar);
                }
                else if (battleChar?.Info?.KeyData == "Enemy_Koakuma_GhostBook")
                {
                    //Debug.Log("找到亡灵之书");
                    BattleSystem.DelayInput(Dead(battleChar));
                }
            }
        }
        IEnumerator Dead(BattleChar battleChar)
        {
            battleChar.Dead();
            yield break;
        }
        IEnumerator BuffAdd(BattleChar battleChar)
        {
            MasterAudio.FadeBusToVolume("BGM", 1f, 0.5f, null, false, false);
            MasterAudio.PlaySound("BGM_Koakuma_TrueEndMode_Change");
            BattleChar patchouli = BattleSystem.instance.CreatEnemy("Enemy_Koakuma_PatchouliGhost", new Vector3(5f, 0f, 0f), true, false);
            patchouli?.BuffAdd("B_Koakuma_Boss_Library", patchouli);
            battleChar.BuffAdd("B_Koakuma_Boss_Library", battleChar);
            BattleSystem.DelayInputAfter((battleChar?.BuffReturn("B_Koakuma_Boss_Speak") as B_Koakuma_Boss_Speak).BackgroundOff());
            yield break;
        }
    }
}