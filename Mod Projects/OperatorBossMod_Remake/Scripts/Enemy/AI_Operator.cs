using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class AI_Operator : AI
    {
        public int Phase = 1;
        public int PhaseTurn = 0;
        //public List<string> phaseGameObjectPath = new List<string>() { "","Operator_BossMod-ModtheArk\\MainBoss_Battle\\MainBoss_Battle.prefab",
        //"Operator_BossMod-ModtheArk\\MainBoss_Battle\\MainBoss_Battle_P2.prefab","Operator_BossMod-ModtheArk\\MainBoss_Battle\\MainBoss_Battle_P3.prefab",
        //"Operator_BossMod-ModtheArk\\MainBoss_Battle\\MainBoss_Battle_P4.prefab","Operator_BossMod-ModtheArk\\MainBoss_Battle\\MainBoss_Battle_P5.prefab"};
        public bool hasVirMoved;
        public void PhaseChange(int newPhase)
        {
            if (Phase < newPhase)
            {
                Phase = newPhase;
                PhaseTurn = 0;
                if (BattleSystem.instance.AllyTeam.AliveChars.Count != 0)
                {
                    BattleSystem.DelayInput(BattleSystem.instance.ForceAction
                      (this.BChar.Skills[1], BattleSystem.instance.AllyTeam.AliveChars.Random(this.BChar.GetRandomClass().Target), false, false, true));
                }
            }
        }
        //public IEnumerator PhaseChange()
        //{
        //    yield return BattleSystem.instance.ForceAction(this.BChar.Skills[1], BattleSystem.instance.AllyTeam.AliveChars.Random(this.BChar.GetRandomClass().Target), false, false, true);
        //    yield break;
        //}
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            int Speed = OriginSpeed;
            switch (Phase)
            {
                case 1:
                    switch (PhaseTurn % 1)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                    }
                    break;
                case 2:
                    switch (PhaseTurn % 2)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        
                    }
                    break;
                case 3:
                    switch (PhaseTurn % 3)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 0;
                                    break;
                                case 1:
                                    Speed = 3;
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        case 2:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                    }
                    break;
                case 4:
                    switch (PhaseTurn % 4)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 0;
                                    break;
                                case 1:
                                    Speed = 3;
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        case 2:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        case 3:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                    }
                    break;
                case 5:
                    switch (PhaseTurn % 2)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Speed = 3;
                                    break;
                                case 1:
                                    Speed = 5;
                                    break;

                            }
                            break;
                    }
                    break;
                case 6:
                    switch (ActionCount)
                    {
                        case 0:
                            Speed = 3;
                            break;
                        case 1:
                            Speed = 5;
                            break;
                        case 2:
                            Speed = 7;
                            break;
                        case 3:
                            Speed = 9;
                            break;
                    }
                    break;
            }
            return Speed;
        }
        public override Skill SkillSelect(int ActionCount)
        {
            Skill skill = null;
            switch (Phase)
            {
                case 1:
                    switch (PhaseTurn % 1)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[0];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[2];
                                    break;

                            }
                            break;
                    }
                    break;
                case 2:
                    switch (PhaseTurn % 2)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[0];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[1];
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[0];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[2];
                                    break;

                            }
                            break;
                  
                    }
                    break;
                case 3:
                    switch (PhaseTurn % 3)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[7];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[0];
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[0];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[2];
                                    break;

                            }
                            break;
                        case 2:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[0];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[1];
                                    break;

                            }
                            break;
                    }
                    break;
                case 4:
                    switch (PhaseTurn % 4)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[7];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[1];
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[2];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[0];
                                    break;

                            }
                            break;
                        case 2:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[1];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[0];
                                    break;

                            }
                            break;
                        case 3:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[2];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[2];
                                    break;

                            }
                            break;
                    }
                    break;
                case 5:
                    switch (PhaseTurn % 2)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[9];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[2];
                                    break;

                            }
                            break;
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    skill = this.BChar.Skills[9];
                                    break;
                                case 1:
                                    skill = this.BChar.Skills[1];
                                    break;

                            }
                            break;
                    }
                    break;
                case 6:
                    switch (ActionCount)
                    {
                        case 0:
                            skill = this.BChar.Skills[2];
                            break;
                        case 1:
                            skill = this.BChar.Skills[1];
                            break;
                        case 2:
                            skill = this.BChar.Skills[2];
                            break;
                        case 3:
                            skill = this.BChar.Skills[9];
                            break;
                    }
                    break;
            }
            return skill;
        }
    }
}

