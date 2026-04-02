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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 无名「无名之实的成熟」
	/// 指向的目标每拥有1层“大酱的照料”，重复释放1次。
	/// </summary>
    public class S_Daiyousei_5:Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public override string DescExtended(string desc)
        {
            //string text;
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc).Replace("&a", num.ToString());
            }
            else
            {
                return base.DescExtended(desc).Replace("&a", "0");
            }
        }
        public override void Init()
        {
            //SkillBasePlus.Target_BaseDMG = 0;
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 20 && BattleSystem.instance != null)
            {
                Fixed_count = 0;
                num = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>()?.HealedNum ?? 0;
                if (num > 0)
                {
                    base.SkillParticleOn();
                }
                else
                {
                    base.SkillParticleOff();
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (num > 0)
            {
                int num1 = num;
                if (num1 >= 3)
                {
                    num1 = 3;
                }
                for (int i = 0; i < num1; i++)
                {
                    BattleSystem.DelayInput(PlusHeal(Targets[0]));
                }
            }
        }
        public IEnumerator PlusHeal(BattleChar battleChar)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            this.BChar.ParticleOut(MySkill, MySkill, battleChar);
        }
        private int num = 0;
    }
}