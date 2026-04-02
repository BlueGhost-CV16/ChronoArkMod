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
	/// 满开
	/// 回合结束时，获得一层该增益。
	/// 该增益达到5层后，下一回合释放「西行寺无余涅槃」并于回合结束时死亡。
	/// </summary>
    public class B_Yuyuko_S_R:Buff, IP_TurnEnd, IP_PlayerTurn, IP_Dead
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.cri = 5 * (StackNum -  1);
            this.PlusPerStat.Damage = 5 * (StackNum - 1);
            this.OnePassive = true;
            if (BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Yuyuko_NoEnd", true))
            {
                BattleSystem.instance.AllyTeam.LucyChar.BuffRemove("B_Yuyuko_NoEnd", true);
            }
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                switch(this.StackNum)
                {
                    case 1:
                        this.PlusStat.DMGTaken = -50;
                        break;
                    case 2:
                        this.PlusStat.DMGTaken = -30;
                        break;
                    case 3:
                        this.PlusStat.DMGTaken = -20;
                        break;
                    case 4:
                        this.PlusStat.DMGTaken = -10;
                        break;
                    default:
                        this.PlusStat.DMGTaken = -0;
                        break;
                }
            }
        }
        public void Turn()
        {
            if (StackNum == 6)
            {
                BattleSystem.DelayInput(this.PhaseEnd_Start());
            }
        }
        public IEnumerator PhaseEnd_Start()
        {
            
            Debug.Log("开始切换立绘！");
            (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("Youmu").
              assetInfo.GetAssetBundle("youmu_dialogue").LoadAsset<GameObject>("Yuyuko_Phase3"));
            //yield return new WaitForSecondsRealtime(0.5f);
            yield return BattleText.InstBattleText_Co(this.BChar, ModManager.getModInfo("Youmu").
              localizationInfo.SystemLocalizationUpdate("BattleDia/Phase3/Endding"), true, 0, 0f);
        }
        public void TurnEnd()
        {
            if (StackNum >= 6)
            {
                this.BChar.Dead();
            }
            else
            {
                this.BChar.BuffAdd("B_Yuyuko_S_R", this.BChar);
            }
        }
        public void Dead()
        {
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                BattleSystem.instance.Reward.Add(ItemBase.GetItem("Yuyuko_Fan"));
            }
        }
    }
}