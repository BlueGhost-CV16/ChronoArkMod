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
	/// <summary>
	/// 符卡层数
	/// 部分卡牌可以消耗符卡资源进行强化。
	/// </summary>
    public class B_Youmu_P : Buff
    {
        public int Spell_Card
        {
            get
            {
                return this._Spell_Card;
            }
            set
            {
                this._Spell_Card = value;
            }
        }
        public int Spell_Energy
        {
            get
            {
                return this._Spell_Energy;
            }
            set
            {
                this._Spell_Energy = value;
            }
        }
        private int _Spell_Card;
        private int _Spell_Energy;
        private readonly int Spell_Energy_Max = 4;
        public void Spell_Energy_Change(int num)
        {
            if (num > 0 && _Spell_Card < 5)
            {
                for (int i = 0; i < num; i++)
                {
                    _Spell_Energy++;
                    this.BuffEffectChange();
                    if (_Spell_Energy >= Spell_Energy_Max)
                    {
                        _Spell_Energy = 0;
                        Spell_Card_Change(1);
                    }
                }
            }
        }
        public void Spell_Card_Change(int num)
        {
            if (num > 0)
            {
                for (int i = 0; i < num; i++)
                {
                    if (_Spell_Card < 5)
                    {
                        _Spell_Card++;
                        this.BuffEffectChange();
                        foreach (IP_SCUpdate ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUpdate>())
                        {
                            //Debug.Log("发现接口！");
                            ip?.SCUpdate(this.BChar, this);
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < -num; i++)
                {
                    if (_Spell_Card > 0)
                    {
                        _Spell_Card--;
                        this.BuffEffectChange();
                        foreach (IP_SCUsed ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUsed>())
                        {
                            //Debug.Log("发现接口！");
                            ip?.SCUsed(this.BChar, this);
                        }
                        foreach (IP_SCUpdate ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUpdate>())
                        {
                            //Debug.Log("发现接口！");
                            ip?.SCUpdate(this.BChar, this);
                        }
                    }
                }
            }
        }
        public bool Spell_Card_Check(int num)
        {
            return _Spell_Card >= num;
        }
        public override void Init()
        {
            base.Init();
            this._Spell_Card = 0;
            this._Spell_Energy = 0;
            if (this.BChar.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Youmu_R_3") != null)
            {
                this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Rare", 3);
            }
            else if (this.BChar.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Youmu_R_2") != null)
            {
                this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Rare", 2);
            }
            else if (this.BChar.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Youmu_R_1") != null)
            {
                this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Rare", 1);
            }
            //else
            //{
            //    this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Rare", 3);
            //}
            BattleSystem.DelayInput(this.I_BuffEffectChange());
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this._Spell_Card.ToString()).Replace("&b", this._Spell_Energy.ToString());
        }
        private IEnumerator I_BuffEffectChange()
        {
            yield return null;
            this.BuffEffectChange();
            yield break;
        }
        private void BuffEffectChange()
        {
            //Debug.Log(_Spell_Card);
            //Debug.Log(_Spell_Energy);
            this?.BE?.GetComponent<Animator>()?.SetBool("Spell_Change", false);
            this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Card", _Spell_Card);
            this?.BE?.GetComponent<Animator>()?.SetInteger("Spell_Energy", _Spell_Energy);
            BattleSystem.DelayInput(this.I_BuffEffectChange_L());
            //this?.BE?.GetComponent<Animator>()?.SetBool("Spell_Change", true);
        }
        private IEnumerator I_BuffEffectChange_L()
        {
            //yield return new WaitForFixedUpdate();
            yield return null;
            this?.BE?.GetComponent<Animator>()?.SetBool("Spell_Change", true);
            yield break;
        }
        //public override void BuffStat()
        //{
        //    base.BuffStat();
        //    foreach (IP_SCUpdate ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUpdate>())
        //    {
        //        //Debug.Log("发现接口！");
        //        ip?.SCUpdate(this.BChar, this);
        //    }
        //}
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.BE.GetComponent<Animator>().SetInteger("Spell_Card", Spell_Card);
        //    this.BE.GetComponent<Animator>().SetInteger("Spell_Energy", Spell_Energy);
        //    this.BE.GetComponent<Animator>().SetBool("Spell_Change", true);
        //}
    }
}