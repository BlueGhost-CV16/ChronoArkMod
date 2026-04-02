using Mokou;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mokou
{
    public class S_Kaguya_Basic : Skill_Extended, IP_TargetAI
    {
        public bool MainBuffCheck()
        {
            if (this.MainBuff == null)
            {
                this.MainBuff = (this.BChar.BuffReturn("B_Kaguya_Trace", false) as B_Kaguya_Trace);
            }
            return this.MainBuff != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainBuffCheck();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MainBuffCheck() && this.MainBuff.Skill_isHeal)
            {
                //Debug.Log("使用不是攻击技能，命中率降低");

                skill_Extended.PlusSkillStat.hit = -80f;
                skill_Extended.CanMultyStack = false;
                SkillD.ExtendedAdd(skill_Extended);
            }
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MainBuffCheck() && this.MainBuff.Skill_isHeal)
            {
                //Debug.Log("使用不是攻击技能，命中率降低");

                skill_Extended.PlusSkillStat.hit = -80f;
                skill_Extended.CanMultyStack = false;
                SkillD.ExtendedDelete(skill_Extended.Name);
            }
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
            {
                list.Add(this.MainBuff.TagetChar);
            }
            return list;
        }
        //public void TargetAIPreview(BattleEnemy MyBchar)
        //{
        //    if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
        //    {
        //        TargetSelects.OneTarget(this.MainBuff.TagetChar);
        //    }
        //}
        public B_Kaguya_Trace MainBuff;
        public Skill_Extended skill_Extended = new Skill_Extended();
    }
}
