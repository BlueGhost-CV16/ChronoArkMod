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
namespace Mokou
{
	/// <summary>
	/// 不死「火鸟 -凤翼天翔-」
	/// 施加无法抵抗的眩晕，立即触发一层重生。
	/// </summary>
    public class S_Mokou_R_3:Skill_Extended, IP_DamageChange//, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            //this.UseNum = 0;
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_MissChain_Ex_P).Particle_Path;
        }
        public int checkCount = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                //this.APChange = -this.UseNum;
                //if (this.BChar.BuffFind("B_Kaguya_MokouMode"))
                //{
                //    if (BattleSystem.instance != null && this.BChar.BuffFind("B_Kaguya_MokouMode", false))
                //    {
                //        num = 4;
                //    }
                //    else
                //    {
                //        num = (this.BChar.Info.LV + 1) / 2;
                //    }
                //}
                if (this.BChar.BuffFind("B_Mokou_0", false) && this.BChar.BuffReturn("B_Mokou_0", false).StackNum >= this.BChar.BuffReturn("B_Mokou_0", false).BuffData.MaxStack)
                {
                    base.SkillParticleOff();
                }
                else
                {
                    base.SkillParticleOn();
                }
            }
        }
        //public override bool Terms()
        //{
        //    bool count = true;
        //    if (this.BChar.BuffFind("B_Mokou_0", false) == true && this.BChar.BuffReturn("B_Mokou_0", false).StackNum >= num)
        //    {
        //        count = false;
        //    }
        //    return count;
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //this.UseNum = 0;
            MasterAudio.PlaySound("Mokou_R3_1");
            //foreach (BattleChar battleChar in Targets)
            //{
            //    battleChar.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, this.BChar, false, 999, false, -1, false);
            //}
            BattleSystem.DelayInput(this.Wait());
            base.SkillUseSingle(SkillD, Targets);
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.MySkill.KeyID == "S_Mokou_R_3")
            {
                Damage -= (int)((float)Damage * 0.75f);
                return Damage;
            }
            else
            {
                return Damage;
            }
        }
        //public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false,
        //    bool NOEFFECT = false, BattleChar Target = null)
        //{
        //    if(Dmg > 0 && Target == this.BChar)
        //    {
        //        this.UseNum++;
        //    }
        //}
        //public int UseNum;
        public IEnumerator Wait()
        {
            //if (this.BChar.BuffFind("B_Mokou_0", false))
            //{
            //    Debug.Log(this.BChar.BuffReturn("B_Mokou_0", false).StackNum);
            //    Debug.Log(this.BChar.BuffReturn("B_Mokou_0", false).BuffData.MaxStack);
            //}
            //MasterAudio.PlaySound("Mokou_R3_1", 1f, null, 0f, null, null, false, false);
            //yield return new WaitForSeconds(2f);
            if (this.BChar.BuffFind("B_Mokou_0", false) && this.BChar.BuffReturn("B_Mokou_0", false).StackNum >= this.BChar.BuffReturn("B_Mokou_0", false).BuffData.MaxStack)
            {
                this.BChar.Damage(this.BChar, this.BChar.Info.get_stat.maxhp, false, true, false, 0, false, false, false);
            }
            else if (this.BChar.Info.KeyData == "Mokou")
            {
                EX_ability_Mokou.MokouRebirth(this.BChar, false, true);
            }
            else
            {
                this.BChar.Damage(this.BChar, this.BChar.Info.get_stat.maxhp, false, true, false, 0, false, false, false);
            }
            yield break;
        }
        public static int num = 0;
    }
}