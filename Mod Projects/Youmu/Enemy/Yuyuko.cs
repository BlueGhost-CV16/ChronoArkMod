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
using System.Diagnostics;
namespace Youmu
{
	/// <summary>
	/// 西行寺幽幽子
	/// </summary>
    public class Yuyuko:AI
    {
        public bool Phase_CountCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            if (BattleSystem.instance.TurnNum == 1 && ActionCount == 0)
            {
                //FirstTurn = false;
                return 0;
            }
            return base.SpeedChange(skill, ActionCount, OriginSpeed);
        }
        public override Skill SkillSelect(int ActionCount)
        {
            //this.Phase5_CountCheck();
            //this.Phase7_CountCheck();
            //if (this.BChar.BuffFind("B_Yuyuko_P_1", false))
            //{
            //    Phase = this.BChar.BuffReturn("B_Yuyuko_P_1", false).StackNum;
            //}
            //else if (this.BChar.BuffFind("B_Yuyuko_S_7", false))
            //{
            //    Phase = 7;
            //}
            Phase_CountCheck();
            Phase = _MainP.Phase;
            switch (Phase)
            {
                case 1:
                    if (_MainP.TurnCount == 1)
                    {
                        TurnCount = 3;
                    }
                    else if (_MainP.PhaseChange)
                    {
                        TurnCount = 4;
                    }
                    else
                    {
                        TurnCount = _MainP.TurnCount % 2;
                    }
                    break;
                case 2:
                    if (_MainP.PhaseChange)
                    {
                        TurnCount = 1;
                    }
                    else
                    {
                        TurnCount = 0;
                    }
                    if (_MainP.TurnCount % 3 == 0)
                    {
                        this.DeadAction = true;
                    }
                    else
                    {
                        this.DeadAction = false;
                    }
                    break;
            }
            switch (Phase)
            {
                case 1:
                    switch (TurnCount)
                    {
                        case 3:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("开场第1次行动:抢动-亡乡「亡我乡 -自尽-」（0）");
                                    return this.BChar.Skills[0];
                                case 1:
                                    Debug.Log("开场第2次行动:华灵「Butterfly Delusion」（1）");
                                    return this.BChar.Skills[1];
                                case 2:
                                    if (BattleEvent_Yuyuko.LunaticMode)
                                    {
                                        Debug.Log("开场第3次行动:樱符「西行樱吹雪」（5）（L难度）");
                                        return this.BChar.Skills[5];
                                    }
                                    else
                                    {
                                        Debug.Log("开场第3次行动:无（非L难度）");
                                        return null;
                                    }
                                default:
                                    Debug.Log("专家：开场第4+次行动:樱符「西行樱吹雪」（5）（全难度）");
                                    return this.BChar.Skills[5];
                            }
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("偶数回合第1次行动:樱符「Sense of Cherry Blossom」（2）（全难度）");
                                    this.BChar.BuffAdd("B_Yuyuko_S_2", this.BChar);
                                    return this.BChar.Skills[2];
                                case 1:
                                case 2:
                                    Debug.Log("偶数回合第2/3次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：偶数回合第4+次行动:樱符「Sense of Cherry Blossom」（2）（全难度）");
                                    return this.BChar.Skills[2];
                            }
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("奇数回合第1次行动:灵符「无寿之梦」（3）（全难度）");
                                    return this.BChar.Skills[3];
                                case 1:
                                    Debug.Log("奇数回合第2次行动:再迷「幻想乡的黄泉归」（4）（全难度）");
                                    return this.BChar.Skills[4];
                                case 2:
                                    Debug.Log("奇数回合第3次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：奇数回合第4+次行动:再迷「幻想乡的黄泉归」（4）（全难度）");
                                    return this.BChar.Skills[4];
                            }
                        default:
                            switch (ActionCount)
                            {
                                case 0:
                                    //Debug.Log("转阶段回合第1次行动:幽蝶「Ghost Spot　- 樱花 -」（6）（全难度）");
                                    //return this.BChar.Skills[6];
                                case 1:
                                case 2:
                                    Debug.Log("转阶段回合第2/3次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：转阶段回合第4+次行动:樱符「西行樱吹雪」（5）（全难度）");
                                    return this.BChar.Skills[5];
                            }
                    }
                case 2:
                case 3:
                    switch (TurnCount)
                    {
                        //case 3:
                        //    switch (ActionCount)
                        //    {
                        //        case 0:
                        //            Debug.Log("转阶段后第1次行动:亡舞「生者必灭之理 -魔境-」（7）");
                        //            return this.BChar.Skills[7];
                        //        case 1:
                        //            Debug.Log("转阶段后第2次行动:樱符「西行樱吹雪」（5）（L难度）");
                        //            return this.BChar.Skills[5];
                        //        case 2:
                        //            Debug.Log("转阶段第3次行动:无（非L难度）");
                        //            return null;
                        //        default:
                        //            Debug.Log("专家：转阶段第4+次行动:樱符「西行樱吹雪」（5）（全难度）");
                        //            return this.BChar.Skills[5];
                        //    }
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("普通回合第1次行动:蝶符「凤蝶纹的死枪」（8）（全难度）");
                                    return this.BChar.Skills[8];
                                case 1:
                                    Debug.Log("普通回合第2次行动:幽曲「埋骨于弘川 -神灵-」（9）（L难度）");
                                    return this.BChar.Skills[9];
                                case 2:
                                    if (DeadAction)
                                    {
                                        Debug.Log("特殊回合第3次行动:寿命「通向无寿国的期票」（10）（全难度）");
                                        this.BChar.BuffAdd("B_Yuyuko_S_10", this.BChar);
                                        return this.BChar.Skills[10];
                                    }
                                    else
                                    {
                                        Debug.Log("普通回合第3次行动:无（全难度）");
                                        return null;
                                    }
                                default:
                                    Debug.Log("专家：普通回合第4+次行动:幽曲「埋骨于弘川 -神灵-」（9）（全难度）");
                                    return this.BChar.Skills[9];
                            }
                        default:
                            switch (ActionCount)
                            {
                                case 0:
                                    //Debug.Log("转阶段回合第1次行动:樱符「完全墨染的樱花 -开花-」（11）（全难度）");
                                    //return this.BChar.Skills[11];
                                case 1:
                                case 2:
                                    Debug.Log("转阶段回合第1/2/3次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：转阶段回合第4+次行动:樱符「西行樱吹雪」（5）（全难度）");
                                    return this.BChar.Skills[5];
                            }
                    }
                //case 3:
                //    switch (ActionCount)
                //    {
                //        case 0:
                //            Debug.Log("第1次行动:3符，烧伤aoe");
                //            return this.BChar.Skills[7];
                //        case 1:
                //            Debug.Log("第2次行动:自机狙（烧伤）");
                //            return this.BChar.Skills[5];
                //        case 2:
                //            if (Lunatic)
                //            {
                //                Debug.Log("第3次行动:自机狙激光（L难度）");
                //                return this.BChar.Skills[9];
                //            }
                //            else
                //            {
                //                Debug.Log("第3次行动:无（非L难度）");
                //                return null;
                //            }
                //        case 3:
                //        case 4:
                //        case 5:
                //        case 7:
                //            Debug.Log("第4/5/7/5次行动:无（全难度）");
                //            return null;
                //        default:
                //            Debug.Log("专家：第9+次行动:3符，烧伤aoe（全难度）");
                //            return this.BChar.Skills[7];
                //    }
                default:
                    Debug.Log("第？个阶段，第?次行动:无（全难度）");
                    return null;
            }
        }
        public B_Yuyuko_P _MainP;
        //private bool FirstTurn = true;
        public bool DeadAction = false;
        public int Phase = 1;
        public int TurnCount = 1;
        //public bool Lunatic = false;
        //public B_Yuyuko_S_5 Phase5_Count;
        //public B_Yuyuko_S_7 Phase7_Count;
    }
}