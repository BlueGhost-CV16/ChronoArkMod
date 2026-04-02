using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData;
using HarmonyLib;
using System.Reflection.Emit;
namespace OperatorBossMod_Remake
{
    public class OperatorBossMod_Remake_Plugin: ChronoArkPlugin
    {
        [PluginConfig("OperatorBossMod_Remake_Plugin", "BlueGhost", "1.0.0")]
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            this.harmony = new Harmony(GetGuid());
            this.harmony.PatchAll();
        }
        [Description("修改闪避结果")]
        [HarmonyPatch(typeof(BattleChar))]
        private class Operator_ChangeDodgePlugin
        {
            // Token: 0x06000256 RID: 598 RVA: 0x0000DC98 File Offset: 0x0000BE98
            [HarmonyPostfix]
            [HarmonyPatch("DodgeCheck")]
            public static void Operator_DodgeCheckTime(SkillParticle SP, BattleChar __instance, ref bool __result)
            {
                foreach (IP_Dodge_Operator ip_Dodge_Operator in BattleSystem.instance.IReturn<IP_Dodge_Operator>())
                {
                    ip_Dodge_Operator?.DodgeOperator(SP.UseStatus, __instance, SP, ref __result);
                }
            }
        }
        //[Description("替换管理员")]
        //[HarmonyPatch(typeof(KingRoomScript), "Battle")]
        //public static class BattlePatch
        //{
        //    public static string OperatorQueue = "Operator_Queue";
        //
        //    [HarmonyTranspiler]
        //    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        //    {
        //        foreach (CodeInstruction instr in instructions)
        //        {
        //            if (instr.Is(OpCodes.Ldsfld, typeof(GDEItemKeys).GetField("EnemyQueue_Queue_S4_King")))
        //            {
        //                yield return new CodeInstruction(OpCodes.Ldsfld, typeof(BattlePatch).GetField("OperatorQueue"));
        //            }
        //            else if (instr.Is(OpCodes.Ldsfld, typeof(GDEItemKeys).GetField("BattleMaps_BattleMap_King")))
        //            {
        //                yield return new CodeInstruction(OpCodes.Ldsfld, typeof(GDEItemKeys).GetField("BattleMaps_BattleMap_Master"));
        //            }
        //            else
        //            {
        //                yield return instr;
        //            }
        //        }
        //    }
        //}
    }
}