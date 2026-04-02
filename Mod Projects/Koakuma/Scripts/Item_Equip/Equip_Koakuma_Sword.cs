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
    /// 七曜元素之书
    /// 进行等待或使用自身的攻击技能后获得1点<color=#ED8B9A>魔力</color>。
    /// 抽取技能后，<color=#ED8B9A>魔力1</color>：向随机敌人释放倒计时为1的“迅捷剑技”（26%攻击力）。
    /// </summary>
    public class Equip_Koakuma_Sword : EquipBase, IP_SkillUse_BasicSkill, IP_TargetedAlly, IP_Magic_Change, IP_BattleEnd
    {
        public int Magic_Num = 0;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.Stat_Update();
        }
        public void MagicChange(Buff MainBuff, int ChangeNum)
        {
            Magic_Num = this.BChar.MagicPower_Count();
            this.Stat_Update();
        }
        public void SkillUseBasicSkill(Skill skill)
        {
            if (skill.Master != this.BChar)
            {
                this.BChar.MagicPower_Change();
            }
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            if (this.BChar.MagicPower_Change(-2))
            {
                Skill skill1 = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", this.BChar, this.BChar.MyTeam);
                skill1.FreeUse = true;
                this.BChar.ParticleOut(skill1, Attacker);
                yield return new WaitForSeconds(0.2f);
            }
            yield break;
            //skill1.Counting = 2;
            //yield return BattleSystem.instance.SkillRandomUseIenum(this.BChar, skill1, Quick: true, UseButton: false);
        }
        public void BattleEnd()
        {
            Magic_Num = 0;
            this.Stat_Update();
        }
        void Stat_Update()
        {
            this.PlusPerStat.Damage = 11 + Magic_Num;
            this.PlusPerStat.Heal = 11 + Magic_Num;
            this.PlusStat.Penetration = 11f + Magic_Num;
            this.PlusStat.hit = 11f + Magic_Num;
            this.PlusStat.cri = 11f + Magic_Num;
            this.PlusStat.PlusCriDmg = 11f + Magic_Num;
            this.PlusStat.HIT_CC = 11f + Magic_Num;
            this.PlusStat.HIT_DEBUFF = 11f + Magic_Num;
            this.PlusStat.HIT_DOT = 11f + Magic_Num;
        }
    }
}