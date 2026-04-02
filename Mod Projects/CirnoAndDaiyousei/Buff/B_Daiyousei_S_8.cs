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
	/// 「湖中少女的守护者」
	/// 自身受到的伤害减少30%并由&a承受该部分伤害。	自身受到治疗时，&a同时受到相当于一半的治疗量的治疗。自身被施加“大酱的照料”时，同时向&a施加。
	/// </summary>
    public class B_Daiyousei_S_8:Buff, IP_DamageTakeChange, IP_Healed, IP_BuffAdd
    {
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar && Dmg > 0)
            {
                if ((int)(Dmg * 0.3f) > 0 && !Preview)
                {
                    this.Usestate_F.Damage(User, (int)(Dmg * 0.3f), false, true);
                }
                return (int)(Dmg * 0.7f);
            }
            else
            {
                return Dmg;
            }
        }
        public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        {
            if (HealedChar == this.BChar && HealNum > 0 && HealNum * 0.5f > 0 && HealedChar != this.Usestate_F && !this.Usestate_F.BuffFind("B_Daiyousei_S_8"))
            {
                this.Usestate_F.Heal(Healer, HealNum * 0.5f, Cri);
            }
        }
        public override void Init()
        {
            base.Init();
            //this.Usestate_F.BuffAdd("B_Daiyousei_S_8_0", this.BChar);
        }
        public override string DescExtended()
        {
            if (base.Usestate_F != null)
            {
                return base.DescExtended().Replace("&a", base.Usestate_F.Info.Name);
            }
            else
            {
                return base.DescExtended().Replace("&a", this.BChar.Info.Name);
            }
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.Usestate_F?.IsDead == true)
            {
                this.SelfDestroy();
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_Daiyousei_0" && !this.Usestate_F.BuffFind("B_Daiyousei_S_8"))
            {
                this.Usestate_F.BuffAdd("B_Daiyousei_0", BuffUser);
            }
        }
    }
}