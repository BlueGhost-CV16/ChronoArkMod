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
using Spine;
using BasicMethods;
namespace Koakuma
{
    /// <summary>
    /// 书符「魔法书誊抄」
    /// 如果牌库中存在魔法书，随机将其中1本复制，触发其的解读并置入手中，附带2回合后弃牌。
    /// 解读：暂时失去一次性。
    /// </summary>
    public class S_Koakuma_3 : Skill_Extended_Koakuma//, IP_SkillSelfExcept
    {
        //public bool SelfExcept(SkillLocation skillLoaction)
        //{
        //    return false;
        //}
        //public override void Init()
        //{
        //    base.Init();
        //    this.Disposable = !base.Koakuma_Readed;
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.Disposable = !base.Koakuma_Readed;
            List<Skill> list = BattleSystem.instance.AllyTeam.Skills_Deck.FindAll((Skill a) => a.AllExtendeds.Find((Skill_Extended b) => b is Skill_Extended_MagicBook) != null);
            if (list.Count > 0)
            {
                Skill skill = list.Random(this.BChar.GetRandomClass().Main);
                //Skill_Extended extended = new Skill_Extended();
                //extended.MySkill.AutoDelete = 2;
                //skill.ExtendedAdd(extended);
                if (base.Koakuma_Readed)
                {
                    Skill skill1 = list.Random(this.BChar.GetRandomClass().Main).CloneSkill(true, this.BChar, null, true);
                    skill1.isExcept = true;
                    BattleSystem.instance.AllyTeam.Add(skill1, true);
                    BattleSystem.DelayInputAfter(this._Read(skill1));
                }
                BattleSystem.instance.AllyTeam.Draw(skill, Read);
            }
        }
        void Read(Skill skill)
        {
            BattleSystem.DelayInputAfter(this._Read(skill));
        }
        IEnumerator _Read(Skill skill)
        {
            foreach (Skill_Extended skill_Extended in skill.AllExtendeds)
            {
                if (skill_Extended is Skill_Extended_Koakuma)
                {
                    Skill_Extended_Koakuma SE = skill_Extended as Skill_Extended_Koakuma;
                    if (!SE.Koakuma_Readed)
                    {
                        SE._KoakumaReaded();
                    }
                }
            }
            yield return new WaitForFixedUpdate();
        }
        //public override void KoakumaReaded()
        //{
        //    base.KoakumaReaded();
        //    this.Disposable = !base.Koakuma_Readed;
        //}
    }
}