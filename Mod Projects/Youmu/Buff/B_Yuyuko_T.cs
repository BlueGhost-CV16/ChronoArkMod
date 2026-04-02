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
	/// 死亡的边界
	/// </summary>
    public class B_Yuyuko_T : Buff
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.Usestate_F.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
            //if (MainPCheck())
            //{
                if (BattleEvent_Yuyuko.LunaticMode && this.BChar.Info.KeyData != "Youmu")
                {
                    this.PlusStat.maxhp = -2 * this.StackNum;
                }
                else
                {
                    this.PlusStat.maxhp = -1 * this.StackNum;
                }
                if (this.StackNum >= 25 && BattleSystem.instance.AllyList.Contains(this.BChar))
                {
                    (this.BChar as BattleAlly).ForceDead();
                }
            //}
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            BattleSystem.DelayInput(this.Del(base.StackNum, this.Usestate_F));
        }
        public IEnumerator Del(int num, BattleChar bc)
        {
            for (int i = 0; i < num; i++)
            {
                this.BChar.BuffAdd("B_Yuyuko_T", bc);
            }
            yield return null;
        }
        public B_Yuyuko_P _MainP;
    }
}