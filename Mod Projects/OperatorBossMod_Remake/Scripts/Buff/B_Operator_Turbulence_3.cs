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
using UnityEngine.Events;
namespace OperatorBossMod_Remake
{
    /// <summary>
    /// 同心合力
    /// 所有角色、怪物无法闪避。抽牌堆对你可见（顺序一致）。（点击露西buff时可查看抽牌堆）
    /// </summary>
    public class B_Operator_Turbulence_3 : Buff, IP_Dodge_Operator
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DodgeOperator(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged)
        {
            Dodged = false;
        }
        public override void BuffOneAwake()
        {
            base.BuffOneAwake();
            this.BuffIcon.AddComponent<Button>().onClick.AddListener(new UnityAction(this.Call));
        }
        public void Call()
        {
            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect
              (BattleSystem.instance.AllyTeam.Skills_Deck, new SkillButton.SkillClickDel(this.SkillSelect),
              "按顺序查看牌库中剩余的所有技能。", false, true, true, false, true));
        }
        public void SkillSelect(SkillButton Mybutton)
        {
        }
    }
}