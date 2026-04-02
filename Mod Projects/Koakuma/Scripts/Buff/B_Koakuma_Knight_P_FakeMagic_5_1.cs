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
    /// 魔力烧灼
    /// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
    /// </summary>
    public class B_Koakuma_Knight_P_FakeMagic_5_1 : Buff, IP_Hit, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", BattleSystem.instance != null ? this.Usestate_L.Info.Name.ToString() : this.BChar.Info.Name);
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != this.BChar.Info.Ally && !SP.SkillData.PlusHit)
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", this.BChar, this.BChar.MyTeam);
                skill.FreeUse = true;
                skill.PlusHit = true;
                BattleSystem.DelayInput(this.Wait());
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, false, false, true, null));
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar && SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != this.BChar.Info.Ally && !SP.SkillData.PlusHit)
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", this.BChar, this.BChar.MyTeam);
                skill.FreeUse = true;
                skill.PlusHit = true;
                BattleSystem.DelayInput(this.Wait());
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, false, false, true, null));
            }
        }
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.5f);
            yield break;
        }
    }
}