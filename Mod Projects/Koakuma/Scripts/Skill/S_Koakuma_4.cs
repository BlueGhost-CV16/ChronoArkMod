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
namespace Koakuma
{
    /// <summary>
    /// 魔符「月夜的轮回」
    /// 如果指向的友军拥有体力极限，则魔力1：额外对那个友军进行一次33%治疗力的治疗。
    /// 该技能被抽取时，魔力8：放逐该技能，将一张魔符「月下的舞踏」加入手中。
    /// 解读：获得3点魔力。
    /// </summary>
    public class S_Koakuma_4 : Skill_Extended_Koakuma
    {
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.reg * 0.33)).ToString());
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    foreach (BattleChar BattleChar in Targets)
        //    {
        //        if (BattleChar.HP < BattleChar.Recovery && this.BChar.MagicPower_Change(-1))
        //        {
        //            BattleSystem.DelayInput(Del(BattleChar));
        //        }
        //    }
        //}
        //IEnumerator Del(BattleChar MainChar)
        //{
        //    MainChar.Heal(this.BChar, 33, 0, 0);
        //    yield return new WaitForFixedUpdate();
        //}
        public override IEnumerator DrawAction()
        {
            BattleSystem.DelayInputAfter(this._MagicCheck());
            return base.DrawAction();
        }
        public override void KoakumaReaded()
        {
            base.KoakumaReaded();
            this.BChar.MagicPower_Change(4);
            //this.MagicCheck();
        }
        IEnumerator _MagicCheck()
        {
            if (this.BChar.MagicPower_Change(-8))
            {
                this.MySkill?.Except_Koakuma();
                BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_4_0", this.BChar, this.BChar.MyTeam).CloneSkill(false, this.BChar, this.MySkill.AllExtendeds), true);
            }
            yield return new WaitForFixedUpdate();
        }
    }
}