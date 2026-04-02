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
    /// 「紫水晶的怪异传说」
    /// 可以选择无法战斗的友军。
    /// 选择存活的友军时，恢复1点法力值，随机将其的一个专属技能加入手中，附带放逐。
    /// 选择无法战斗的友军时，解除其的无法战斗状态并恢复所有生命值，给予其幽灵虚弱减益。
    /// </summary>
    public class S_Koakuma_P_3_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (!Targets[0].IsDead)
            {
                BattleSystem.instance.AllyTeam.AP++;
                List<Skill> list = new List<Skill>();
                list.AddRange(Targets[0].GetSkill_Koakuma());
                foreach (Skill s in list)
                {
                    s.isExcept = true;
                }
                //List<GDESkillData> list2 = new List<GDESkillData>();
                //foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
                //{
                //    if (gdeskillData.User == Targets[0].Info.KeyData && !gdeskillData.Disposable && !gdeskillData.Except)
                //    {
                //        list2.Add(gdeskillData);
                //    }
                //}
                //if (list2.Count > 0)
                //{
                //    foreach (GDESkillData gdeskillData2 in list2)
                //    {
                //        if (gdeskillData2 != null && !gdeskillData2.KeyID.IsNullOrEmpty())
                //        {
                //            Skill skill = Skill.TempSkill(gdeskillData2.KeyID, Targets[0], BattleSystem.instance.AllyTeam).CloneSkill(false, null, null, false);
                //            skill.isExcept = true;
                //            list.Add(skill);
                //        }
                //    }
                //}
                if (list.Count > 0)
                {
                    BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del), ScriptLocalization.System_SkillSelect.CreateSkill));
                }
            }
            else
            {
                Targets[0].IsDead = false;
                Targets[0].Heal(this.BChar, Targets[0].GetStat.maxhp, false, true);
                Targets[0].BuffAdd("B_Koakuma_P_3_1_0", this.BChar);
            }
        }
        public void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, true);
        }
    }
}