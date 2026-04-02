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
namespace AkiSister
{
	/// <summary>
	/// 秋穰子
	/// </summary>
    public class Boss_AkiMinoriko : AI
    {
        public override Skill SkillSelect(int ActionCount)
        {
            switch (BattleSystem.instance.TurnNum % 4)
            {
                case 0:
                    switch (ActionCount)
                    {
                        case 0:
                            return this.BChar.Skills[4];
                        case 1:
                            return this.BChar.Skills[5];
                        default:
                            return this.BChar.Skills[4];
                    }
                case 1:
                    switch (ActionCount)
                    {
                        case 0:
                            return this.BChar.Skills[0];
                        case 1:
                            return null;
                        default:
                            return this.BChar.Skills[0];
                    }
                case 2:
                    switch (ActionCount)
                    {
                        case 0:
                            return this.BChar.Skills[3];
                        case 1:
                            return this.BChar.Skills[2];
                        default:
                            return this.BChar.Skills[2];
                    }
                case 3:
                    switch (ActionCount)
                    {
                        case 0:
                            return this.BChar.Skills[1];
                        case 1:
                            return null;
                        default:
                            return this.BChar.Skills[1];
                    }
                default:
                    Debug.Log("第？个阶段，第?次行动:无");
                    return base.SkillSelect(ActionCount);
            }
        }
    }
}