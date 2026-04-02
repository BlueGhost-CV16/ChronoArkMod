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
	/// 书符「魔法书整理」
	/// 如果抽牌堆中存在「谜之魔法书」，将其置于牌库顶。
	/// 进行1次阅读。
	/// </summary>
    public class S_Koakuma_0 : Skill_Extended_Koakuma
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (base.Koakuma_Readed)
            {
                List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true);
                for (int i = 0; i < 2; i++)
                {
                    if (buffs.Count >= 1)
                    {
                        Buff buff = buffs.Random(this.BChar.GetRandomClass().Main);
                        buffs.Remove(buff);
                        buff.SelfDestroy();
                    }
                }
            }
            List<Skill> list = BattleSystem.instance.AllyTeam.Skills_Deck.FindAll((Skill a) => a.AllExtendeds.Find((Skill_Extended b) => b is Skill_Extended_MagicBook) != null);
            if (list.Count > 0)
            {
                Skill skill = list.Random(this.BChar.GetRandomClass().Main);
                BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skill);
                BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, skill);
            }
            CustomMethods.Read_Again();
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            //{
            //    if (skill.MySkill.KeyID == "S_Koakuma_P_0")
            //    {
            //        break;
            //    }
            //}
        }
    }
}