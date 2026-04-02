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
namespace Mokou
{
	/// <summary>
	/// 蓬莱山辉夜
	/// </summary>
    public class Kaguya:AI
    {
        public bool Phase5_CountCheck()
        {
            if (this.Phase5_Count == null)
            {
                this.Phase5_Count = (this.BChar.BuffReturn("B_Kaguya_S_5", false) as B_Kaguya_S_5);
            }
            return this.Phase5_Count != null;
        }
        public bool Phase6_CountCheck()
        {
            if (this.Phase6_Count == null)
            {
                this.Phase6_Count = (this.BChar.BuffReturn("B_Kaguya_S_6", false) as B_Kaguya_S_6);
            }
            return this.Phase6_Count != null;
        }
        public override Skill SkillSelect(int ActionCount)
        {
            this.Phase5_CountCheck();
            this.Phase6_CountCheck();
            if (this.BChar.BuffFind("B_Kaguya_P_1",false))
            {
                Phase = this.BChar.BuffReturn("B_Kaguya_P_1", false).StackNum;
            }
            else if (this.BChar.BuffFind("B_Kaguya_S_6", false))
            {
                Phase = 6;
            }
            if (this.BChar.BuffFind("B_Kaguya_Lunatic", false))
            {
                Lunatic = true;
            }
            switch (Phase)
            {
                case 1:
                    switch (ActionCount)
                    {
                        case 0:
                            if (Normal == 0)
                            {
                                Debug.Log("第1次行动:1符，从右扫到左");
                                return this.BChar.Skills[0];
                            }
                            else
                            {
                                Debug.Log("第1次行动:1符，从左扫到右");
                                return this.BChar.Skills[1];
                            }
                        case 1:
                            if (Lunatic)
                            {
                                if (Normal == 0)
                                {
                                    Debug.Log("第2次行动:1符，从左扫到右（L难度）");
                                    Normal = 1;
                                    return this.BChar.Skills[1];
                                }
                                else
                                {
                                    Debug.Log("第2次行动:1符，从右扫到左（L难度）");
                                    Normal = 0;
                                    return this.BChar.Skills[0];
                                }
                            }
                            else
                            {
                                Debug.Log("第2次行动:小玉弹（N难度）");
                                return this.BChar.Skills[2];
                            }
                        case 2:
                            if (Lunatic)
                            {
                                if (Normal == 0)
                                {
                                    Normal = 1;
                                    Debug.Log("第3次行动:小玉弹（L难度）");
                                    return this.BChar.Skills[2];
                                }
                                else
                                {
                                    Normal = 0;
                                    Debug.Log("第3次行动:小玉弹（L难度）");
                                    return this.BChar.Skills[2];
                                }
                            }
                            else
                            {
                                if (Normal == 0)
                                {
                                    Debug.Log("第3次行动:无（N难度）");
                                    Normal = 1;
                                    return null;
                                }
                                else
                                {
                                    Debug.Log("第3次行动:无（N难度）");
                                    Normal = 0;
                                    return null;
                                }
                            }
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            Debug.Log("第4/5/6/7次行动:无（全难度）");
                            return null;
                        default:
                            Debug.Log("专家：第8+次行动:小玉弹（全难度）");
                            return this.BChar.Skills[2];
                    }
                case 2:
                    switch (ActionCount)
                    {
                        case 0:
                            Debug.Log("第1次行动:2符，眩晕激光");
                            return this.BChar.Skills[3];
                        case 1:
                        case 2:
                        case 3:
                            Debug.Log("第2/3/4次行动:星星弹");
                            return this.BChar.Skills[4];
                        case 4:
                            if (Lunatic)
                            {
                                Debug.Log("第5次行动:自机狙（L难度）");
                                return this.BChar.Skills[5];
                            }
                            else
                            {
                                Debug.Log("第5次行动:无（非L难度）");
                                return null;
                            }
                        case 5:
                        case 6:
                            Debug.Log("第6/7次行动:无（全难度）");
                            return null;
                        default:
                            Debug.Log("专家：第8+次行动:星星弹（全难度）");
                            return this.BChar.Skills[4];
                    }
                case 3:
                    switch (ActionCount)
                    {
                        case 0:
                            Debug.Log("第1次行动:3符，烧伤aoe");
                            return this.BChar.Skills[6];
                        case 1:
                            Debug.Log("第2次行动:自机狙（烧伤）");
                            return this.BChar.Skills[7];
                        case 2:
                            if (Lunatic)
                            {
                                Debug.Log("第3次行动:自机狙激光（L难度）");
                                return this.BChar.Skills[8];
                            }
                            else
                            {
                                Debug.Log("第3次行动:无（非L难度）");
                                return null;
                            }
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            Debug.Log("第4/5/6/7次行动:无（全难度）");
                            return null;
                        default:
                            Debug.Log("专家：第8+次行动:3符，烧伤aoe（全难度）");
                            return this.BChar.Skills[6];
                    }
                case 4:
                    switch (ActionCount)
                    {
                        case 0:
                            Debug.Log("第1次行动:4符，眩晕攻击");
                            return this.BChar.Skills[9];
                        case 1:
                        case 2:
                            Debug.Log("第2/3次行动:星星弹");
                            return this.BChar.Skills[4];
                        case 3:
                            if (Lunatic)
                            {
                                Debug.Log("第4次行动:非眩晕攻击（L难度）");
                                return this.BChar.Skills[10];
                            }
                            else
                            {
                                Debug.Log("第4次行动:无（非L难度）");
                                return null;
                            }
                        case 4:
                        case 5:
                        case 6:
                            Debug.Log("第5/6/7次行动:无（全难度）");
                            return null;
                        default:
                            Debug.Log("专家：第8+次行动:非眩晕攻击（全难度）");
                            return this.BChar.Skills[10];
                    }
                case 5:
                    this.Phase5_CountCheck();
                    if (Lunatic)
                    {
                        switch (Phase5_Count.turn_count)
                        {
                            case 1:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，aoe攻击");
                                        return this.BChar.Skills[11];
                                    case 1:
                                        Debug.Log("第2次行动:七连击自机狙");
                                        return this.BChar.Skills[12];
                                    case 2:
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第3/4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            case 2:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，aoe攻击");
                                        return this.BChar.Skills[11];
                                    case 1:
                                    case 2:
                                        Debug.Log("第2/3次行动:5符，攻击");
                                        return this.BChar.Skills[13];
                                    case 3:
                                        Debug.Log("第4次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            case 3:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，aoe攻击");
                                        return this.BChar.Skills[11];
                                    case 1:
                                        Debug.Log("第2次行动:5符，溅射攻击");
                                        return this.BChar.Skills[15];
                                    case 2:
                                        Debug.Log("第3次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            default:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，溅射攻击");
                                        return this.BChar.Skills[15];
                                    case 1:
                                        Debug.Log("第2次行动:5符，溅射攻击");
                                        return this.BChar.Skills[15];
                                    case 2:
                                        Debug.Log("第3次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                        }
                    }
                    else
                    {
                        switch (Phase5_Count.turn_count)
                        {
                            case 1:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，aoe攻击");
                                        return this.BChar.Skills[11];
                                    case 1:
                                        Debug.Log("第2次行动:七连击自机狙");
                                        return this.BChar.Skills[12];
                                    case 2:
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第3/4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            case 2:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，攻击");
                                        return this.BChar.Skills[13];
                                    case 1:
                                        Debug.Log("第2次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 2:
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第3/4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            case 3:
                                switch (ActionCount)
                                {
                                    case 0:
                                    case 1:
                                        Debug.Log("第1/2次行动:5符，攻击");
                                        return this.BChar.Skills[13];
                                    case 2:
                                        Debug.Log("第3次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                            default:
                                switch (ActionCount)
                                {
                                    case 0:
                                        Debug.Log("第1次行动:5符，溅射攻击");
                                        return this.BChar.Skills[15];
                                    case 1:
                                        Debug.Log("第2次行动:六连击自机狙");
                                        return this.BChar.Skills[14];
                                    case 2:
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 6:
                                        Debug.Log("第3/4/5/6/7次行动:无（全难度）");
                                        return null;
                                    default:
                                        Debug.Log("专家：第8+次行动:5符，aoe攻击（全难度）");
                                        return this.BChar.Skills[11];
                                }
                        }
                    }
                case 6:
                    switch (Phase6_Count.turn_count)
                    {
                        case 0:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("第1次行动:终符1，aoe攻击");
                                    return this.BChar.Skills[16];
                                case 1:
                                    Debug.Log("第2次行动:四连击自机狙");
                                    return this.BChar.Skills[17];
                                case 2:
                                    Debug.Log("第3次行动:终符1，aoe攻击");
                                    return this.BChar.Skills[16];
                                case 3:
                                    Debug.Log("第4次行动:四连击自机狙");
                                    return this.BChar.Skills[17];
                                case 4:
                                case 5:
                                case 6:
                                    Debug.Log("第5/6/7次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：第8+次行动:终符1，aoe攻击（全难度）");
                                    return this.BChar.Skills[16];
                            }
                        case 1:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("第1次行动:终符2，aoe攻击");
                                    return this.BChar.Skills[18];
                                case 1:
                                    Debug.Log("第2次行动:自机狙");
                                    return this.BChar.Skills[19];
                                case 2:
                                    Debug.Log("第3次行动:终符2，aoe攻击");
                                    return this.BChar.Skills[18];
                                case 3:
                                    Debug.Log("第4次行动:自机狙");
                                    return this.BChar.Skills[19];
                                case 4:
                                case 5:
                                case 6:
                                    Debug.Log("第5/6/7次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：第8+次行动:终符2，aoe攻击（全难度）");
                                    return this.BChar.Skills[18];
                            }
                        case 2:
                            switch (ActionCount)
                            {
                                case 0:
                                case 1:
                                case 2:
                                case 3:
                                    Debug.Log("第1/2/3/4次行动:终符3，aoe攻击");
                                    return this.BChar.Skills[20];
                                case 4:
                                case 5:
                                case 6:
                                    Debug.Log("第5/6/7次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：第8+次行动:终符3，aoe攻击（全难度）");
                                    return this.BChar.Skills[20];
                            }
                        case 3:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("第1次行动:终符4，aoe攻击");
                                    return this.BChar.Skills[21];
                                case 1:
                                    Debug.Log("第2次行动:八连击自机狙");
                                    return this.BChar.Skills[22];
                                case 2:
                                    Debug.Log("第3次行动:终符4，aoe攻击");
                                    return this.BChar.Skills[21];
                                case 3:
                                    Debug.Log("第4次行动:八连击自机狙");
                                    return this.BChar.Skills[22];
                                case 4:
                                case 5:
                                case 6:
                                    Debug.Log("第5/6/7次行动:无（全难度）");
                                    return null;
                                default:
                                    Debug.Log("专家：第8+次行动:终符4，aoe攻击（全难度）");
                                    return this.BChar.Skills[21];
                            }
                        default:
                            switch (ActionCount)
                            {
                                case 0:
                                    Debug.Log("第1次行动:蝶弹aoe");
                                    return this.BChar.Skills[24];
                                case 1:
                                    Debug.Log("第2次行动:玉弹aoe");
                                    return this.BChar.Skills[2];
                                case 2:
                                    Debug.Log("第3次行动:刀弹aoe");
                                    return this.BChar.Skills[25];
                                case 3:
                                    Debug.Log("第4次行动:星星弹aoe");
                                    return this.BChar.Skills[4];
                                case 4:
                                    Debug.Log("第5次行动:椭圆玉弹aoe");
                                    return this.BChar.Skills[23];
                                case 5:
                                    Debug.Log("第6次行动:札弹aoe");
                                    return this.BChar.Skills[26];
                                case 6:
                                    Debug.Log("第7次行动:永夜返-终（全难度）");
                                    return this.BChar.Skills[27];
                                default:
                                    Debug.Log("专家：第8+次行动:永夜返-终（全难度）");
                                    return this.BChar.Skills[27];
                            }
                    }
                default:
                    Debug.Log("第？个阶段，第?次行动:无（全难度）");
                    return null;
            }
        }
        public B_Kaguya_P MainP
        {
            get
            {
                if (this._MainP == null)
                {
                    this._MainP = (this.BChar.BuffReturn("B_Kaguya_P", false) as B_Kaguya_P);
                }
                return this._MainP;
            }
        }
        private int Normal = 0;
        private int Phase = 1;
        private bool Lunatic = false;
        public B_Kaguya_P _MainP;
        public B_Kaguya_S_5 Phase5_Count;
        public B_Kaguya_S_6 Phase6_Count;
    }
}