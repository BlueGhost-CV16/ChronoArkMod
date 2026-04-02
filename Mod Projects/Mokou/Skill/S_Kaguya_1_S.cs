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
namespace Mokou
{
	/// <summary>
	/// 难题「龙颈之玉　-五色的弹丸-」
	/// 每回合结束时，如果至少一半的角色没有体力极限（向上取整），恢复所有友方5点体力值；反之，下一回合开始时辉夜恢复所有生命值。
	/// </summary>
    public class S_Kaguya_1_S:Skill_Extended, IP_TurnEndButtonEnemy
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public int checkCount = 0;
        public override void FixedUpdate()
        {
            //if (BattleSystem.instance.TurnNum >= 1 && BattleSystem.instance.EffectDelays.Count == 0 &&
            //  BattleSystem.instance.EffectDelaysAfter.Count == 0 && BattleSystem.instance.AllyTeam.Skills.Count > 10)
            //{
            //    BattleSystem.instance.AllyTeam.Skills[1].Delete();
            //}
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                count1 = BattleSystem.instance.AllyList.Count;
                List<BattleAlly> list = new List<BattleAlly>();
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.Hp == battleAlly.Recovery)
                    {
                        list.Add(battleAlly);
                    }
                }
                count2 = list.Count;
                if (count2 >= (count1 + 1) / 2)
                {
                    BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum = true;
                    base.SkillParticleOn();
                }
                else
                {
                    BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum = false;
                    base.SkillParticleOff();
                }
            }
        }
        public override bool Terms()
        {
            return false;
        }
        public void TurnEndButtonEnemy()
        {
            EX_ability_Mokou.Turn_ChackConundrum(0, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
        }
        public int count1 = 0;
        public int count2 = 0;
    }
}