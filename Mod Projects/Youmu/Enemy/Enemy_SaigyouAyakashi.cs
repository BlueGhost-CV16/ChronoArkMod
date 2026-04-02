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
    /// 西行妖
    /// </summary>
    public class Enemy_SaigyouAyakashi : AI
    {
        public bool Phase_CountCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_S_R", false) as B_Yuyuko_S_R);
            }
            return this._MainP != null;
        }
        public override Skill SkillSelect(int ActionCount)
        {
            Phase_CountCheck();
            if (Phase_CountCheck())
            {
                Turn = _MainP.StackNum - 1;
            }
            switch (Turn)
            {
                case 0:
                    Debug.Log("第1回合：无行动");
                    return null;
                case 1:
                    Debug.Log("第1次行动:「反魂蝶 -一分咲-」（0）");
                    return this.BChar.Skills[0];
                case 2:
                    Debug.Log("第2次行动:「反魂蝶 -三分咲-」（1）");
                    return this.BChar.Skills[1];
                case 3:
                    Debug.Log("第3次行动:「反魂蝶 -五分咲-」（2）");
                    return this.BChar.Skills[2];
                case 4:
                    Debug.Log("第4次行动:「反魂蝶 -八分咲-」（3）");
                    return this.BChar.Skills[3];
                case 5:
                default:
                    switch (ActionCount)
                    {
                        case 0:
                            Debug.Log("第5次行动:「西行寺无余涅槃」（4）");
                            return this.BChar.Skills[4];
                        default:
                            Debug.Log("决死回合：无其余行动");
                            return null;
                    }
            }
        }
        public B_Yuyuko_S_R _MainP;
        public int Turn = 0;
    }
}