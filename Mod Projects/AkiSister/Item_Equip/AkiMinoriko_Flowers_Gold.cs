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
using NLog.Targets;
using System.Windows.Forms;
namespace AkiSister
{
    /// <summary>
    /// 角罂粟花
    /// 自身治疗友军时，如果其拥有体力极限，向其施加1层<color=#FFA500>[香气]</color>增益。
    /// 对友军进行治疗时，进行一次判定：如果治疗的结果因目标身上的受到治疗量增加/减少发生改变，则额外进行一次治疗。
    /// 此次治疗的治疗量为前述效果的改变量，且不会受到目标身上受到治疗量增加/减少效果的影响。
    /// <color=#00FFFF>所祝福之人具有纯净的特质。</color>
    /// </summary>
    public class AkiMinoriko_Flowers_Gold : EquipBase, IP_Heal_Aki
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Heal = 20;
            this.PlusStat.HIT_DOT = 20f;
        }
        public void HealAki(BattleChar Target, float HealNum)
        {
            if (/*Target.HP < Target.Recovery && */Target.Info.Ally)
            {
                Target.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
            }
            if (Target.GetStat.HEALTaken != 100f && Target.Info.Ally)
            {
                int num = (int)Misc.PerToNum(HealNum, Math.Abs(Target.GetStat.HEALTaken - 100f));
                BattleSystem.DelayInputAfter(this.Del(Target, num));
            }
        }
        public IEnumerator Del(BattleChar Target, int HealNum)
        {
            HealAki(this.BChar, Target, HealNum, this.BChar.GetCri());
            //HealTimeAdd();
            yield return null;
            yield break;
        }
        public void HealAki(BattleChar User, BattleChar Target, int Hel, bool Cri, bool Force = false)
        {
            if (Target.Dummy || Target.IsLucyNoC || Target.IsDead)
            {
                return;
            }
            GameObject gameObject = Misc.UIInst(Target?.BattleInfo?.EffectViewOb);
            gameObject.transform.position = Target.Info.Ally ? Target.GetPos() : Target.GetTopPos();
            int num = Hel;
            if (num != 0)
            {
                if (num < 0)
                {
                    num = 0;
                }
                bool flag = false;
                if (Target != User && Target.Info.Ally == User.Info.Ally && Target is BattleAlly && Target.HP <= 0)
                {
                    flag = true;
                }
                foreach (IP_Heal_User ip_Heal_User in User.IReturn<IP_Heal_User>(null))
                {
                    if (ip_Heal_User != null)
                    {
                        num += ip_Heal_User.Heal_User(Target, num);
                    }
                }
                if (Cri)
                {
                    num = (int)((float)num * (1.5f + User.GetStat.PlusCriHeal * 0.01f));
                }
                if (Target.Info.get_stat.CantHeal)
                {
                    num = 0;
                }
                foreach (IP_HealChange ip_HealChange in Target.IReturn<IP_HealChange>(null))
                {
                    ip_HealChange?.HealChange(User, Target, ref num, Cri, ref Force);
                }
                gameObject.GetComponent<EffectView>().Heal(num, Cri, Target.Info.Ally);
                if (!Target.GetStat.CantOverHealing && Force)
                {
                    Target.Recovery += num;
                }
                int overHeal = Target.HP + num - Target.Recovery;
                Target.HP += num;
                foreach (IP_Healed ip_Healed in Target.IReturn<IP_Healed>(null))
                {
                    ip_Healed?.Healed(User, Target, num, Cri, overHeal);
                }
                if (Target.HP <= 0)
                {
                    flag = false;
                }
                if (flag)
                {
                    Target.BattleInfo.ScriptOut.Text_Healed(Target);
                }
            }
            else
            {
                gameObject.GetComponent<EffectView>().Heal(num, Cri, Target.Info.Ally);
            }
        }
        //public void HealTimeAdd()
        //{
        //    this.Heal_time++;
        //    //EffectView.TextOutSimple(this.BChar, ModManager.getModInfo("AkiSister").localizationInfo.SyetemLocalizationUpdate("BattleDia/AkiSizuha_Flowers/Dodge"));
        //    if (this.Heal_time >= 30)
        //    {
        //        for (int i = 0; i < this.MyChar.Equip.Count; i++)
        //        {
        //            if (this.MyChar.Equip[i] == this.MyItem)
        //            {
        //                this.MyChar.Equip[i] = ItemBase.GetItem("AkiMinoriko_Flowers_Gold");
        //            }
        //        }
        //    }
        //}
        //public int Heal_time = 0;
    }
}