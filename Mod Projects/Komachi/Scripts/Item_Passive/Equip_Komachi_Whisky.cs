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
namespace Komachi
{
	/// <summary>
	/// 教父
	/// 所有目标每次解除减益或受到超过层数上限的减益时：
	/// 如果是友军，受到相当于施加者30%攻击力的治疗；
	/// 如果是敌人，受到相当于施加者30%攻击力的痛苦伤害。
	/// “浓烈的北方威士忌和杏仁利口酒混合，非常古典的调酒。口感也相当硬汉，普通的妖怪应付不来。”
	/// </summary>
    public class Equip_Komachi_Whisky : PassiveItemBase, IP_BuffAdd, IP_DeBuffStackDestroy_Komachi//, IP_BuffUpdate
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DeBuffStackDestroy(BattleChar buffMaster, Buff buff)
        {
            try
            {
                if (buffMaster == BattleSystem.instance.AllyTeam.LucyChar || buffMaster == BattleSystem.instance.AllyTeam.DummyChar ||
                    buff.Usestate_L == BattleSystem.instance.AllyTeam.LucyChar || buff.Usestate_L == BattleSystem.instance.AllyTeam.DummyChar ||
                    buffMaster.IsDead || buff.Usestate_L.IsDead)
                {
                    return;
                }
                BattleSystem.DelayInput(this.Delay(buff.Usestate_L, buffMaster));
                //if (buffMaster?.Info?.Ally ?? false)
                //{
                //    buffMaster?.Heal(buff?.Usestate_L, (int)(buff?.Usestate_L?.GetStat.atk * 0.3), false);
                //}
                //else
                //{
                //    buffMaster?.Damage(buff?.Usestate_L, (int)(buff?.Usestate_L?.GetStat.atk * 0.3), false, true);
                //}
            }
            catch
            {
        
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            try
            {
                if (BuffTaker == BattleSystem.instance.AllyTeam.LucyChar || BuffTaker == BattleSystem.instance.AllyTeam.DummyChar ||
                    BuffUser == BattleSystem.instance.AllyTeam.LucyChar || BuffUser == BattleSystem.instance.AllyTeam.DummyChar ||
                    BuffTaker.IsDead || BuffUser.IsDead)
                {
                    return;
                }
                Buff MainBuff = BuffTaker?.BuffReturn(addedbuff.BuffData.Key);
                if (MainBuff != null && MainBuff.BuffData.Debuff && MainBuff.StackNum >= MainBuff.BuffData.MaxStack && !BuffTaker.IsDead)
                {
                    BattleSystem.DelayInput(this.Delay(BuffUser, BuffTaker));
                    //if (BuffTaker?.Info?.Ally ?? false)
                    //{
                    //    BuffTaker?.Heal(BuffUser, (int)(BuffUser?.GetStat.atk * 0.3), false);
                    //}
                    //else
                    //{
                    //    BuffTaker?.Damage(BuffUser, (int)(BuffUser?.GetStat.atk * 0.3), false, true);
                    //}
                }
            }
            catch
            {

            }
        }
        public IEnumerator Delay(BattleChar BuffUser, BattleChar BuffTaker)
        {
            yield return new WaitForSecondsRealtime(0.07f);
            base.ShinyEffect();
            if (BuffTaker?.Info?.Ally ?? false)
            {
                BuffTaker?.Heal(BuffUser, (int)(BuffUser?.GetStat.atk * 0.3), false);
            }
            else
            {
                BuffTaker?.Damage(BuffUser, (int)(BuffUser?.GetStat.atk * 0.3), false, true);
            }
            yield return null;
        }
        //public void BuffUpdate(Buff MyBuff)
        //{
        //    if (!MyBuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "BE_Komachi_Whisky"))
        //    {
        //        MyBuff.AddBuffEx(new BE_Komachi_Whisky());
        //    }
        //}
    }
}