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
    /// 七曜元素之书
    /// 战斗开始时获得4点魔力，使用自身的放逐技能后获得1点魔力。
    /// 回合结束时，魔力7：使该装备的属性增加7%。（战斗结束后恢复）
    /// </summary>
    public class Equip_Koakuma_SevenMagicBook : EquipBase, IP_BattleStart_Ones, IP_SkillUseHand_Team, IP_TurnEnd, IP_BattleEnd
    {
        public int Magic_Num = 1;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            Magic_Num = 1;
            this.Stat_Update();
            //this.PlusPerStat.Damage = 7;
            //this.PlusPerStat.Heal = 7;
            //this.PlusStat.hit = 7f;
            //this.PlusStat.dod = 7f;
            //this.PlusStat.cri = 7f;
            //this.PlusStat.HIT_CC = 7f;
            //this.PlusStat.HIT_DEBUFF = 7f;
            //this.PlusStat.HIT_DOT = 7f;
            //this.PlusStat.RES_CC = 7f;
            //this.PlusStat.RES_DEBUFF = 7f;
            //this.PlusStat.RES_DOT = 7f;
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.BChar.MagicPower_Change(7);
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == this.BChar && (skill.isExcept || skill.Disposable))
            {
                this.BChar.MagicPower_Change(1);
            }
        }
        public void TurnEnd()
        {
            if (this.BChar.MagicPower_Change(-7))
            {
                Magic_Num++;
                this.Stat_Update();
            }
        }
        public void BattleEnd()
        {
            Magic_Num = 1;
            this.Stat_Update();
        }
        void Stat_Update()
        {
            this.PlusPerStat.Damage = 7 * Magic_Num;
            this.PlusPerStat.Heal = 7 * Magic_Num;
            this.PlusStat.hit = 7f * Magic_Num;
            this.PlusStat.dod = 7f * Magic_Num;
            this.PlusStat.cri = 7f * Magic_Num;
            this.PlusStat.HIT_CC = 7f * Magic_Num;
            this.PlusStat.HIT_DEBUFF = 7f * Magic_Num;
            this.PlusStat.HIT_DOT = 7f * Magic_Num;
            this.PlusStat.RES_CC = 7f * Magic_Num;
            this.PlusStat.RES_DEBUFF = 7f * Magic_Num;
            this.PlusStat.RES_DOT = 7f * Magic_Num;
        }
    }
}