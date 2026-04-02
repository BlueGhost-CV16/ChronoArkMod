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
using static Koakuma.Koakuma_Plugin;
using UnityStandardAssets.ImageEffects;
using UnityEngine.Rendering.PostProcessing;
namespace Koakuma
{
    /// <summary>
    /// 迅捷剑技
    /// 队伍每抽取6个技能，吟唱1本魔法书（添加一次随机魔法书行动）。
    /// 自身倒计时栏中每有1次行动，受到的伤害降低15%。
    /// </summary>
    public class B_Koakuma_Boss_P : Buff, IP_Draw, IP_DamageTakeChange, IP_BuffObject_Updata_Koakuma
    {
        private BV_Koakuma_Boss _MainP;
        BV_Koakuma_Boss MainP
        {
            get
            {
                if (this._MainP != null)
                {
                    return this._MainP;
                }
                if (BattleSystem.instance == null || this.BChar == null)
                {
                    return null;
                }
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() != null)
                {
                    _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                    _MainP.MainBoss = this.BChar;
                    return _MainP;
                }
                else
                {
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                    _MainP.MainBoss = this.BChar;
                }
                return null;
            }
        }
        private int Draw_Count = 0;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                }
                _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                _MainP.MainBoss = this.BChar;
            }
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", MainP.Healed_Count.ToString());
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (MainP != null)
            {
                this.PlusPerStat.Damage = MainP.BuffStat["atk"];
                this.PlusPerStat.Heal = MainP.BuffStat["reg"];
                this.PlusStat.Penetration = MainP.BuffStat["pen"];
                this.PlusStat.hit = MainP.BuffStat["hit"];
                this.PlusStat.cri = MainP.BuffStat["cri"];
                this.PlusStat.crihit = -MainP.BuffStat["crihit"];
                this.PlusStat.CRIGetDMG = -MainP.BuffStat["crigetdmg"];
                this.PlusStat.PlusCriDmg = MainP.BuffStat["cridmg"];
                this.PlusStat.PlusCriHeal = MainP.BuffStat["criheal"];
                this.PlusStat.dod = MainP.BuffStat["dod"];
                this.PlusStat.def = MainP.BuffStat["def"];
                this.PlusStat.DMGTaken = -MainP.BuffStat["dmgtaken"];
                this.PlusStat.HEALTaken = MainP.BuffStat["healtaken"];
                this.PlusStat.HIT_CC = MainP.BuffStat["hit_debuff"];
                this.PlusStat.HIT_DEBUFF = MainP.BuffStat["hit_debuff"];
                this.PlusStat.HIT_DOT = MainP.BuffStat["hit_debuff"];
                this.PlusStat.RES_CC = MainP.BuffStat["res_debuff"];
                this.PlusStat.RES_DEBUFF = MainP.BuffStat["res_debuff"];
                this.PlusStat.RES_DOT = MainP.BuffStat["res_debuff"];
            }
        }
        public void BuffObject_Updata(BuffObject obj)
        {
            obj.StackText.text = this.Draw_Count.ToString();
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (!NotDraw && BattleSystem.instance.TurnNum < BattleSystem.instance.FogTurn - 1)
            {
                this.Draw_Count++;
            }
            if (Draw_Count >= 8)
            {
                Draw_Count = 0;
                BattleSystem.DelayInputAfter(this.Del());
            }
            //yield return new WaitForSeconds(0.3f);
            yield return null;
            yield break;
        }
        private IEnumerator Del()
        {
            //List<BattleChar> list = new List<BattleChar>();
            //Skill skill = Skill.TempSkill("S_Koakuma_Boss_P", BChar, BChar.MyTeam);
            //list.AddRange((BChar as BattleEnemy).Ai.TargetSelect(skill));
            //BattleSystem.instance.EnemyCastEnqueue(BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1);
            BattleSystem.DelayInput(BasicMethods.CustomMethods.AddSkillToEnemyQueue("S_Koakuma_Boss_P", BChar, BChar as BattleEnemy, 1));
            yield break;
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if ((BChar as BattleEnemy)?.SkillQueue?.Count > 0)
            {
                Dmg = (int)(Dmg * (1 - 0.15 * (BChar as BattleEnemy).SkillQueue.Count));
            }
            if (this?.BChar?.GetStat.PerfectShield ?? false)
            {
                return 1;
            }
            return Dmg >= 0 ? Dmg : 0;
        }
    }
}