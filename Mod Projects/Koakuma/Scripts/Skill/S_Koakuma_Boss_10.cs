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
using System.Runtime.InteropServices;
using System.Web.UI;
using UnityEngine.SocialPlatforms;
namespace Koakuma
{
    /// <summary>
    /// 魔导「魔界辐射波动机构」
    /// 优先指向最右侧的目标。
    /// 该技能从右向左分配真实伤害（至少保留1点体力），溢出部分以痛苦伤害均分并等量治疗自身。
    /// </summary>
    public class S_Koakuma_Boss_10 : Skill_Extended, IP_TargetAI, IP_DamageChange
    {
        int AllDamage = 0;
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            BattleSystem.DelayInput(this.Del());
        }
        IEnumerator Del()
        {
            for (int i = BattleSystem.instance.AllyTeam.AliveChars.Count - 1; i >= 0; i--)
            {
                BattleChar battleChar = BattleSystem.instance.AllyTeam.AliveChars[i];
                if (AllDamage > 0)
                {
                    if (AllDamage > battleChar.HP - 1)
                    {
                        GameObject gameObject = Misc.UIInst(battleChar.BattleInfo.EffectViewOb);
                        gameObject.transform.position = battleChar.GetTopPos();
                        gameObject.GetComponent<EffectView>().InputDamage(battleChar.HP - 1, false, battleChar.Info.Ally, true);
                        AllDamage -= battleChar.HP - 1;
                        battleChar.HP = 1;
                        //battleChar?.gameObject?.GetComponent<EffectView>()?.InputDamage(battleChar.HP - 1, false, battleChar.Info.Ally, true);
                    }
                    else
                    {
                        GameObject gameObject = Misc.UIInst(battleChar.BattleInfo.EffectViewOb);
                        gameObject.transform.position = battleChar.GetTopPos();
                        gameObject.GetComponent<EffectView>().InputDamage(AllDamage, false, battleChar.Info.Ally, true);
                        battleChar.HP -= AllDamage;
                        AllDamage = 0;
                        //battleChar?.gameObject?.GetComponent<EffectView>()?.InputDamage(AllDamage, false, battleChar.Info.Ally, true);
                        yield break;
                    }
                }
                yield return new WaitForSecondsRealtime(0.3f);
            }
            yield return new WaitForSecondsRealtime(0.5f);
            if (AllDamage > 0)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    battleChar.Damage(this.BChar, AllDamage / BattleSystem.instance.AllyList.Count, false, true);
                }
                this.BChar.Heal(this.BChar, AllDamage, false);
            }
            yield break;
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            return new List<BattleChar>
            {
                BattleSystem.instance.AllyTeam.AliveChars[BattleSystem.instance.AllyTeam.AliveChars.Count - 1]
            };
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            AllDamage = Damage;
            return 0;
        }
    }
}