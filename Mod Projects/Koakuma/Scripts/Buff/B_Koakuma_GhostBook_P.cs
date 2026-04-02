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
using System.Windows.Forms;
namespace Koakuma
{
    /// <summary>
    /// 亡灵之书
    /// </summary>
    public class B_Koakuma_GhostBook_P : Buff, IP_SkillUse_User, IP_DamageTake, IP_PlayerTurn
    {
        BV_Koakuma_Boss MainP;
        List<string> Stat = new List<string>()
        {
            "atk", "reg", "pen", "hit", "cri", "crihit", "crigetdmg", "cridmg", "criheal", "dod", "def", "dmgtaken", "healtaken", "hit_debuff", "res_debuff"
        };
        //public bool Ones = false;
        public bool PainDamage = false;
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
                MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
            }
            //if (!Ones)
            //{
            //    Ones = true;
            //    PainDamage = RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, 50);
            //}
        }
        public override void BuffStat()
        {
            base.BuffStat();
            BuffCheck();
        }
        public override string DescExtended()
        {
            string text = "";
            string list = "\n" + Misc.InputColor(CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_GhostBook_P_0"), PainDamage ? "FFDA00FF" : "919191FF");
            text += list;
            string list1 = "\n" + Misc.InputColor(CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_GhostBook_P_1"), !PainDamage ? "FFDA00FF" : "919191FF");
            text += list1;
            return base.DescExtended().Replace("&a", text);
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            MainP.BuffStat[Stat.Random(this.BChar.GetRandomClass().Main)] += 6;
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (PainDamage&& User != null && !User.IsDead  && User != BattleSystem.instance.DummyChar && User != BattleSystem.instance.AllyTeam.LucyChar)
            {
                BattleSystem.DelayInput(this.DMG(User, Dmg));
            }
        }
        IEnumerator DMG(BattleChar User, int Dmg)
        {
            User?.Damage(this.BChar, (int)(Dmg * 0.15), false, true);
            yield return null;
            yield break;
        }
        public void Turn()
        {
            PainDamage = RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, 50);
            BuffCheck();
        }
        void BuffCheck()
        {
            this.PlusPerStat.Damage = PainDamage ? 0 : 20;
            this.PlusPerStat.Heal = PainDamage ? 0 : 20;
            this.PlusStat.HEALTaken = PainDamage ? 0 : 20;
            this.PlusStat.hit = PainDamage ? 0 : 20;
            this.PlusStat.cri = PainDamage ? 0 : 20;
            this.PlusStat.Penetration = PainDamage ? 0 : 20;
            this.PlusStat.def = PainDamage ? 0 : 20;
            this.PlusStat.dod = PainDamage ? 0 : 20;
            this.PlusStat.HIT_CC = PainDamage ? 0 : 20;
            this.PlusStat.HIT_DEBUFF = PainDamage ? 0 : 20;
            this.PlusStat.HIT_DOT = PainDamage ? 0 : 20;
            this.PlusStat.RES_CC = PainDamage ? 0 : 20;
            this.PlusStat.RES_DEBUFF = PainDamage ? 0 : 20;
            this.PlusStat.RES_DOT = PainDamage ? 0 : 20;
        }
    }
}