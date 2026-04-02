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
    /// 琪露诺的圣剑
    /// 受到攻击后，获得1层“勇气”增益。
    /// 第三回合开始时，将一张奥义「超⑨武神霸斩」加入手中。
    /// <color=#919191>看起来很好吃，实际上由于被原使用者的正义感所浸染而变得坚硬无比。</color>
    /// </summary>
    public class Cirno_CirnoSword : EquipBase, IP_Hit, IP_Dodge, IP_PlayerTurn, IP_BattleStart_Ones
    {
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar && SP.SkillData.IsDamage)
            {
                this.BChar.BuffAdd("B_Cirno_Explorer_0", this.BChar);
            }
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage)
            {
                this.BChar.BuffAdd("B_Cirno_Explorer_0", this.BChar);
            }
        }
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 3f;
            this.PlusStat.def = 18f;
            this.PlusStat.hit = 9f;
            this.PlusPerStat.MaxHP = 27;
            //this.PlusStat.maxhp = 27;
            this.PlusStat.AggroPer = 80;
        }
        public void Turn()
        {
            Turn_count++;
            if (Turn_count == 3)
            {
                Skill skill = Skill.TempSkill("S_Cirno_R_Ex", BChar, BChar.MyTeam);
                BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            Turn_count = 0;
        }
        private int Turn_count = 0;
    }
}