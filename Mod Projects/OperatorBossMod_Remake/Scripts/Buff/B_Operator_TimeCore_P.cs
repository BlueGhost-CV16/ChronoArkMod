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
using System.ComponentModel;
using NLog.Targets;
namespace OperatorBossMod_Remake
{
    /// <summary>
    /// 机械共生体
    /// 优先攻击生命最高的角色。
    /// 死亡时对生命最高的角色造成50点痛苦伤害，回复3点法力值并获得1个临时遗物。
    /// 受到伤害的目标每持有一个病毒状态，受到伤害减少50%。
    /// （当前目标为：XX）
    /// </summary>
    public class B_Operator_TimeCore_P : Buff, IP_Dead, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //ModManager.getModInfo("OperatorBossMod_Remake").
            //  assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //  LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_3.prefab").
            //  GetComponent<EnemyCustom>().Animation = AddressableLoadManager.LoadAsyncCompletion<AnimationClip>
            //  ("Assets/ModTheArk/ModEditorV2/Enemy/ModEditor_EnemyNone.anim", AddressableLoadManager.ManageType.None);
            //ModManager.getModInfo("OperatorBossMod_Remake").
            //  assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //  LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_2.prefab").
            //  GetComponent<EnemyCustom>().Animation = AddressableLoadManager.LoadAsyncCompletion<AnimationClip>
            //  ("Assets/ModTheArk/ModEditorV2/Enemy/ModEditor_EnemyNone.anim", AddressableLoadManager.ManageType.None);
            //ModManager.getModInfo("OperatorBossMod_Remake").
            //  assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //  LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_1.prefab").
            //  GetComponent<EnemyCustom>().Animation = AddressableLoadManager.LoadAsyncCompletion<AnimationClip>
            //  ("Assets/ModTheArk/ModEditorV2/Enemy/ModEditor_EnemyNone.anim", AddressableLoadManager.ManageType.None);
            //ModManager.getModInfo("OperatorBossMod_Remake").
            //  assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //  LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_0.prefab").
            //  GetComponent<EnemyCustom>().Animation = AddressableLoadManager.LoadAsyncCompletion<AnimationClip>
            //  ("Assets/ModTheArk/ModEditorV2/Enemy/ModEditor_EnemyNone.anim", AddressableLoadManager.ManageType.None);
            //ModManager.getModInfo("OperatorBossMod_Remake").
            //  assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //  LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore.prefab").
            //  GetComponent<EnemyCustom>().Animation = AddressableLoadManager.LoadAsyncCompletion<AnimationClip>
            //  ("Assets/ModTheArk/ModEditorV2/Enemy/ModEditor_EnemyNone.anim", AddressableLoadManager.ManageType.None);
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&target", BattleSystem.instance.AllyTeam.FindChar_HighHP().Info.Name);
        }
        public void Dead()
        {
            BattleSystem.instance.AllyTeam.AP += 3;
            CustomMethods.GetEquip();
            int Dmg = this.DamageChange_Target(50, BattleSystem.instance.AllyTeam.FindChar_HighHP());
            BattleSystem.instance.AllyTeam.FindChar_HighHP().Damage(this.MyChar.GetBattleChar, Dmg, false, true);
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.Master != this.MyChar.GetBattleChar)
            {
                return Damage;
            }
            return this.DamageChange_Target(Damage, Target);
            //double num = 1;
            //if (Target.BuffFind("B_Operator_P_1_Alpha"))
            //{
            //    num -= 0.5;
            //}
            //if (Target.BuffFind("B_Operator_P_1_Beta"))
            //{
            //    num -= 0.5;
            //}
            //if (Target.BuffFind("B_Operator_P_1_Gamma"))
            //{
            //    num -= 0.5;
            //}
            //if (num <= 0)
            //{
            //    return 1;
            //}
            //else
            //{
            //    return (int)(Damage * num);
            //}
        }
        private int DamageChange_Target(int Damage, BattleChar Target)
        {
            double num = 1;
            if (Target.BuffFind("B_Operator_P_1_Alpha"))
            {
                num -= 0.5;
            }
            if (Target.BuffFind("B_Operator_P_1_Beta"))
            {
                num -= 0.5;
            }
            if (Target.BuffFind("B_Operator_P_1_Gamma"))
            {
                num -= 0.5;
            }
            if (num <= 0)
            {
                return 1;
            }
            else
            {
                return (int)(Damage * num);
            }
        }
        private int Now_Time = 0;
        //private bool Changed = false;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Now_Time++;
            switch (Now_Time)
            {
                //case 60:
                //    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                //      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                //      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore.prefab"));
                //    break;
                case 60:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_3.prefab"));
                    break;
                case 63:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_2.prefab"));
                    break;
                case 67:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_1.prefab"));
                    break;
                case 70:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_0.prefab"));
                    break;
                case 85:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_1.prefab"));
                    break;
                case 88:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_2.prefab"));
                    break;
                case 92:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_3.prefab"));
                    break;
                case 95:
                    (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
                      assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
                      LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore.prefab"));
                    Now_Time = 0;
                    break;
            }
            //if (Now_Time >= 30)
            //{
            //    Now_Time = 0;
            //    if (Changed)
            //    {
            //        Changed = false;
            //        (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
            //          assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //          LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore.prefab"));
            //    }
            //    else
            //    {
            //        Changed = true;
            //        (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
            //          assetInfo.GetAssetBundle("operatorbossmod_remakeunityassetbundle").
            //          LoadAsset<GameObject>("Assets/ModAssets/Enemy/Operator_TimeCore/Operator_TimeCore_0.prefab"));
            //    }
            //}
        }
    }
}