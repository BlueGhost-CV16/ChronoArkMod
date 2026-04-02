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
namespace Youmu
{
    public class Youmu_Roukanken : EquipBase, IP_EquipItem, IP_DragEquip, IP_DealDamage, IP_DamageChange_sumoperation, IP_EnemyAwake//, IP_SkillUse_Target
    {
        private bool double_sword = false;
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -10;
            this.PlusStat.hit = 20f;
        }
        public void EnemyAwake(BattleChar Enemy)
        {
            Enemy.BuffAdd("B_Youmu_Roukanken_T", this.BChar);
        }
        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            //PlusDamage = 0;
            //if (SkillD.Master == this.BChar && SkillD.IsDamage && !View)
            //{
            //    PlusDamage += 2;
            //}
            if (double_sword && Cri && SkillD.IsDamage)
            {
                PlusDamage += Damage / 2;
            }
        }
        public void DealDamage(BattleChar battleChar, int dmg, bool cri, bool dot)
        {
            //if (double_sword && cri)
            //{
            //    //battleChar.Damage(this.BChar, (int)(dmg * 0.5f), Cri: false, Pain: false);
            //    BattleSystem.DelayInput(Damage_C(battleChar, dmg));
            //}
            if (!dot)
            {
                //battleChar.Damage(this.BChar, (int)(dmg * 0.3f), Cri: false, Pain: true);
                BattleSystem.DelayInput(Damage_P(battleChar, dmg, cri));
            }
        }
        public IEnumerator Damage_P(BattleChar battleChar, int Dmg ,bool cri)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (Dmg * 0.3f >1)
            {
                yield return battleChar.Damage(this.BChar, (int)(Dmg * 0.3f), Cri: cri, Pain: true);
            }
            yield break;
        }
        public IEnumerator Damage_C(BattleChar battleChar, int Dmg)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            if (Dmg * 0.5f > 1)
            {
                yield return battleChar.Damage(this.BChar, (int)(Dmg * 0.5f), Cri: this.BChar.GetCri(battleChar), Pain: false);
            }
            yield break;
        }
        //public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool cri)
        //{
        //    if (DMG > 0)
        //    {
        //        //hit.Damage(this.BChar, (int)(DMG * 0.3f), Cri: false, Pain: true);
        //        BattleSystem.DelayInput(Damage_P(hit, DMG));
        //    }
        //}
        public IEnumerator ItemEquip(Item_Equip equip)
        {
            yield return new WaitForFixedUpdate();
            if (MyChar?.Equip?.Find((ItemBase a) => a != null && a.itemkey == "Youmu_Hakurouken") != null)
            {
                //Debug.Log("Ë«½£ºÏèµ£¡");
                PlusStat.cri = 50f;
                double_sword = true;
            }
            else
            {
                //Debug.Log("Î´·¢ÏÖË«½£");
                PlusStat.cri = 0f;
                double_sword = false;
            }
            yield break;
        }

        public IEnumerator DragEquip(Item_Equip equip)
        {
            yield return new WaitForFixedUpdate();
            if (MyChar?.Equip?.Find((ItemBase a) => a != null && a.itemkey == "Youmu_Hakurouken") != null)
            {
                //Debug.Log("Ë«½£ºÏèµ£¡");
                PlusStat.cri = 50f;
                double_sword = true;
            }
            else
            {
                //Debug.Log("Î´·¢ÏÖË«½£");
                PlusStat.cri = 0f;
                double_sword = false;
            }
            yield break;
        }
    }
}