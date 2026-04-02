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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 大妖精
    /// Passive:
    /// 所有友方在受到攻击后，大妖精会立即对其进行一次10%治疗力的治疗。
    /// </summary>
    public class P_Daiyousei : Passive_Char, IP_BattleStart_Ones//, IP_TargetedAlly, IP_LevelUp
    {
        public void BattleStart(BattleSystem Ins)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                battleAlly.BuffAdd("B_Daiyousei_P", this.BChar);
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        //public void LevelUp()
        //{
        //    if (!Skin_Check)
        //    {
        //        if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>() == null)
        //        {
        //            PlayData.TSavedata.AddCustomValue(new DaiyouseiSkinCustomValue());
        //        }
        //        if ((CharacterSkinData.GetEnableSkinData("Daiyousei")?.Key) == "Daiyousei_Hope")
        //        {
        //            Daiyousei_Skin = true;
        //            PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>().DaiyouseiSkin = true;
        //        }
        //        this.Skin_Check = true;
        //    }
        //}
        //public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        //{
        //    yield return new WaitForSecondsRealtime(0.1f);
        //    if (Daiyousei_Skin)
        //    {
        //        foreach (BattleChar SaveTarget in SaveTargets)
        //        {
        //            if (SaveTarget.Info.Ally && SaveTarget.BuffFind("B_Daiyousei_0"))
        //            {
        //                BattleSystem.DelayInput(PlusHit(Attacker));
        //                SaveTarget.BuffReturn("B_Daiyousei_0").SelfStackDestroy();
        //                BChar.BuffAdd("B_Daiyousei_Hope_0", this.BChar);
        //                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HopeNum += 1;
        //                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedNum += 1;
        //            }
        //        }
        //    }
        //    yield break;
        //}
        //private IEnumerator PlusHit(BattleChar Attacker)
        //{
        //    yield return new WaitForSecondsRealtime(0.2f);
        //    Skill skill2 = Skill.TempSkill("S_Daiyousei_Hope_P_0", this.BChar, this.BChar.MyTeam);
        //    Skill_Extended skill_Extended = new Skill_Extended();
        //    if (this.BChar.BuffFind("B_Daiyousei_Hope_0"))
        //    {
        //        skill_Extended.PlusSkillPerStat.Damage = (int)(this.BChar.GetStat.atk * 0.1f * this.BChar.BuffReturn("B_Daiyousei_Hope_0")?.StackNum);
        //    }
        //    else
        //    {
        //        skill_Extended.PlusSkillPerStat.Damage = 0;
        //    }
        //    skill2.ExtendedAdd(skill_Extended);
        //    skill2.PlusHit = true;
        //    skill2.FreeUse = true;
        //    BChar.ParticleOut(skill2, Attacker);
        //    yield break;
        //}
        //private bool Skin_Check = false;
    }
}