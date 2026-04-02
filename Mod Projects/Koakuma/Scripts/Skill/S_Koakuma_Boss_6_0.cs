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
namespace Koakuma
{
    /// <summary>
    /// 魔导「极阻对空制退构筑」
    /// 优先攻击输出位角色，如果队伍中不存在输出位角色则对所有敌人释放。
    /// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
    /// </summary>
    public class S_Koakuma_Boss_6_0 : Skill_Extended, IP_ChangeDamageState
    {
        public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (SP.SkillData.MySkill.KeyID == this.MySkill.MySkill.KeyID)
            {
                ToPain = true;
            }
        }
    }
}