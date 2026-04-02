using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkiSister
{
    public static class EX_AkiSizuha_P
    {
        public static bool LeafCheck(Skill skill)
        {
            return skill.ExtendedFind<SE_AkiSizuha_P>() != null;
        }
        public static void LeafAdd(Skill skill)
        {
            if (!LeafCheck(skill))
            {
                skill.ExtendedAdd("SE_AkiSizuha_P");
            }
        }
        public static void FlowerAdd(BattleChar bc, int num = 1, bool Boss = false)
        {
            if (Boss)
            {
                BattleChar battleChar = BattleSystem.instance.AllyList.Random(bc.GetRandomClass().Main);
                for (int i = 0; i < num; i++)
                {
                    Skill skill = Skill.TempSkill("S_AkiSizuha_Boss_P", battleChar, battleChar.MyTeam);
                    battleChar.MyTeam.Add(skill, true);
                }
            }
            else
            {
                for (int i = 0; i < num; i++)
                {
                    Skill skill = Skill.TempSkill("S_AkiSizuha_P", bc, bc.MyTeam);
                    bc.MyTeam.Add(skill, true);
                }
            }
        }
        public static void FlowerAdd_Deck(BattleChar bc, int num = 1, bool Boss = false)
        {
            if (Boss)
            {
                BattleChar battleChar = BattleSystem.instance.AllyList.Random(bc.GetRandomClass().Main);
                for (int i = 0; i < num; i++)
                {
                    Skill skill = Skill.TempSkill("S_AkiSizuha_Boss_P", battleChar, battleChar.MyTeam);
                    battleChar.MyTeam.Skills_Deck?.Insert(0, skill);
                }
            }
            else
            {
                for (int i = 0; i < num; i++)
                {
                    Skill skill = Skill.TempSkill("S_AkiSizuha_P", bc, bc.MyTeam);
                    bc.MyTeam.Skills_Deck?.Insert(0, skill);
                }
            }
        }
        public static void BuffAdd(BattleChar bc, bool EnemyTeam = false)
        {
            List<BattleChar> BattleTeamList = new List<BattleChar>();
            BattleTeamList.AddRange((bc.Info.Ally ^ EnemyTeam) ? BattleSystem.instance.AllyTeam.AliveChars : BattleSystem.instance.EnemyTeam.AliveChars);
            if (bc.BuffFind("B_AkiSizuha_P_S") && bc.BuffReturn("B_AkiSizuha_P_S").StackNum >=
                  bc.BuffReturn("B_AkiSizuha_P_S").BuffData.MaxStack)
            {
                BattleTeamList.Remove(bc);
                BattleTeamList.Random(bc.GetRandomClass().Main).BuffAdd("B_AkiSizuha_P_S", bc);
            }
            else
            {
                bc.BuffAdd("B_AkiSizuha_P_S", bc);
            }
        }
        public static void DebuffAdd(BattleChar bc, bool AllyTeam = false)
        {
            List<BattleChar> BattleTeamList = new List<BattleChar>();
            BattleTeamList.AddRange((bc.Info.Ally ^ AllyTeam) ? BattleSystem.instance.EnemyTeam.AliveChars : BattleSystem.instance.AllyTeam.AliveChars);
            List<BattleChar> CharList = new List<BattleChar>();
            CharList.AddRange(BattleTeamList);
            foreach (BattleChar battleChar in BattleTeamList)
            {
                if (battleChar.BuffFind("B_AkiSizuha_P_T") && battleChar?.BuffReturn("B_AkiSizuha_P_T")?.StackNum >=
                  battleChar?.BuffReturn("B_AkiSizuha_P_T")?.BuffData?.MaxStack)
                {
                    CharList.Remove(battleChar);
                }
            }
            BattleChar MainChar = CharList.Count > 0 ? CharList.Random(bc.GetRandomClass().Main) :
              BattleTeamList.Random(bc.GetRandomClass().Main);
            MainChar?.BuffAdd("B_AkiSizuha_P_T", bc);
        }
    }
}
