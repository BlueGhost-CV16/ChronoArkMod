using BasicMethods;
using ChronoArkMod;
using ChronoArkMod.ModData;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using Spine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Koakuma
{
    public static class CustomMethods
    {
        [Description("便捷进LangSystem")]
        public static string KoakumaLanguage(string text)
        {
            return ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate(text);
        }
        [Description("便捷进Asset")]
        public static ModAssetInfo KoakumaAsset()
        {
            return ModManager.getModInfo("Koakuma")?.assetInfo;
        }
        [Description("便捷读object")]
        public static string KoakumaObject<T>(string text) where T : UnityEngine.Object
        {
            return KoakumaAsset()?.ObjectFromAsset<T>("koakumaunityassetbundle", text);
        }
        [Description("魔法书技能类名")]
        public static List<string> MagicBook_Name = new List<string>()
        {
            "S_Koakuma_P_0", "S_Koakuma_P_1",
            "S_Koakuma_P_2", "S_Koakuma_P_3",
            "S_Koakuma_P_4", "S_Koakuma_P_5",
            "S_Koakuma_P_6", "S_Koakuma_P_7",
            "S_Koakuma_P_8", "S_Koakuma_P_9",
            "S_Koakuma_P_10", "S_Koakuma_P_11",
            "S_Koakuma_P_12"
        };
        public static List<string> MagicBook_Name_Used = new List<string>();
        public static List<Skill> MagicBook_Skill = new List<Skill>();
        [Description("记录已经生成的魔法书")]
        public static void MagicBook_Name_Add(String Name)
        {
            if (!MagicBook_Name_Used.Contains(Name))
            {
                MagicBook_Name_Used.Add(Name);
            }
        }
        [Description("魔法书技能初始化")]
        public static void MagicBook_Skill_Init(BattleChar MainChar)
        {
            MagicBook_Skill.Clear();
            //MagicBook_Skill_Clear();
            foreach (string MagicBook in MagicBook_Name)
            {
                Skill skill = Skill.TempSkill(MagicBook, MainChar, MainChar.MyTeam);
                MagicBook_Skill.Add(skill);
            }
        }
        //[Description("魔法书技能清空")]
        //public static void MagicBook_Skill_Clear()
        //{
        //    MagicBook_Skill.Clear();
        //}
        [Description("魔法书收集")]
        public static IEnumerator MagicBook_Collect(BattleChar MainChar)
        {
            MagicBook_Skill_Init(MainChar);
            //int num = 0;
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            if (SkillList.Count > 0)
            {
                List<Skill> AllSkills = new List<Skill>();
                List<Skill> ChooseSkillList = new List<Skill>();
                var RandomList = SkillList.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(SkillList.Count > 7 ? 7 : SkillList.Count);
                AllSkills.AddRange(RandomList);
                int num = AllSkills.Count > 3 ? 3 : AllSkills.Count;
                for (int i = 0; i < num; i++)
                {
                    bool Choosed = false;
                    yield return BattleSystem.I_OtherSkillSelect(AllSkills, ChoosedSkill, KoakumaLanguage("Battle/Description/Koakuma_MagicBook_Collect"), back: true);
                    yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                    if (!Choosed)
                    {
                        break;
                    }
                    void ChoosedSkill(SkillButton skillButton)
                    {
                        Choosed = true;
                        ChooseSkillList.Add(skillButton.Myskill);
                        BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                        AllSkills.Remove(skillButton.Myskill);
                    }
                }
                //if (ChooseSkillList.Count > 0)
                //{
                //    foreach (Skill skill in ChooseSkillList)
                //    {
                //        num++;
                //    }
                //}
                if (ChooseSkillList.Count > 0)
                {
                    List<Skill> BookList = new List<Skill>();
                    var RandomList1 = MagicBook_Skill.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(MagicBook_Skill.Count)).Take(ChooseSkillList.Count);
                    BookList.AddRange(RandomList1);
                    yield return BattleSystem.I_OtherSkillSelect(BookList, ChoosedBook, KoakumaLanguage("Battle/Description/Koakuma_MagicBook_Collect_0"));
                    void ChoosedBook(SkillButton skillButton)
                    {
                        MainChar.MyTeam.Skills_Deck?.InsertRandom(MainChar.GetRandomClass().Main, skillButton.Myskill);
                        CustomMethods.MagicBook_Name_Add(skillButton.Myskill.MySkill.KeyID);
                    }
                    yield return new WaitForFixedUpdate();
                }
                else
                {
                    MainChar.MyTeam.Skills_Deck?.InsertRandom(MainChar.GetRandomClass().Main, Skill.TempSkill("S_Koakuma_P", MainChar, MainChar.MyTeam));
                }
            }
            else
            {
                MainChar.MyTeam.Skills_Deck?.InsertRandom(MainChar.GetRandomClass().Main, Skill.TempSkill("S_Koakuma_P", MainChar, MainChar.MyTeam));
            }
            foreach (IP_Collect_After_Koakuma ip in BattleSystem.instance.IReturn<IP_Collect_After_Koakuma>())
            {
                ip?.Collect();
            }
            //List<Skill> list = new List<Skill>();
            //for (int i = 0; i < num; i++)
            //{
            //    list.Add(MagicBook_Skill.Random(MainChar.GetRandomClass().Main));
            //}
        }
        [Description("阅读的实现")]
        public static IEnumerator Read(ReadInput input = null)
        {
            MasterAudio.PlaySound("BookFlip");
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck.Take(3));
            if (SkillList.Count > 0)
            {
                Reading = false;
                yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill_Read, KoakumaLanguage("Battle/Description/Koakuma_Read"), back: true);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill_Read(SkillButton skillButton)
                {
                    Reading = true;
                    //BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Draw(skillButton.Myskill, Drawinput);
                    foreach (IP_Read_Draw_Koakuma ip in BattleSystem.instance.IReturn<IP_Read_Draw_Koakuma>())
                    {
                        ip?.Read(skillButton.Myskill);
                    }
                }
                void Drawinput(Skill skill)
                {
                    //Delay.Enqueue(BasicMethods.CustomMethods.SelectHandSkills(1, action: Readed, false, false));
                    BattleSystem.DelayInputAfter(BasicMethods.CustomMethods.SelectHandSkills(1, action: Readed, desc: KoakumaLanguage("Battle/Description/Koakuma_Read_0"), canReturn: false));
                    foreach (Skill_Extended skill_Extended in skill.AllExtendeds)
                    {
                        if (skill_Extended is Skill_Extended_Koakuma)
                        {
                            Skill_Extended_Koakuma SE = skill_Extended as Skill_Extended_Koakuma;
                            if (!SE.Koakuma_Readed)
                            {
                                SE._KoakumaReaded();
                            }
                        }
                    }
                    input?.Invoke(skill);
                }
                void Readed(SkillButton skillButton)
                {
                    foreach (IP_Read_After_Koakuma ip in BattleSystem.instance.IReturn<IP_Read_After_Koakuma>())
                    {
                        ip?.Readed(skillButton.Myskill);
                    }
                    bool Except = false;
                    if (skillButton.Myskill.isExcept/* && skillButton.Myskill.AP == 0*/)
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                        {
                            if (battleChar.BuffFind("B_Koakuma_R_0"))
                            {
                                Except = true;
                                break;
                            }
                        }
                    }
                    if (Except)
                    {
                        BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(skillButton.Myskill.Master, skillButton.Myskill, UseButton: false));
                        //if (BattleSystem.instance != null && skillButton.Myskill.AllExtendeds != null)
                        //{
                        //    foreach (Skill_Extended skill_Extended in skillButton.Myskill.AllExtendeds)
                        //    {
                        //        if (skill_Extended is Skill_Extended_MagicBook book)
                        //        {
                        //            if (book.Koakuma_Readed)
                        //            {
                        //                BattleSystem.DelayInputAfter(BattleSystem.instance.AllyTeam._Draw());
                        //            }
                        //            break;
                        //        }
                        //    }
                        //}
                        if (skillButton.Myskill.MySkill.Target.Key == GDEItemKeys.s_targettype_choiceskill)
                        {
                            skillButton.Myskill?.Except_Koakuma();
                        }
                    }
                    else
                    {
                        BattleSystem.DelayInput(skillButton.Myskill.I_SkillBackToDeck(canExceptBack: true));
                    }
                    if (Read_Delay.Count > 0)
                    {
                        BattleSystem.DelayInputAfter(Read_Delay.Dequeue());
                    }
                    else
                    {
                        Reading = false;
                    }
                }
            }
            yield return new WaitForFixedUpdate();
        }
        public delegate void ReadInput(Skill skill);
        public static bool Reading = false;
        public static Queue<IEnumerator> Read_Delay = new Queue<IEnumerator>();
        [Description("用于实现再次阅读（新开连锁）")]
        public static void Read_Again(ReadInput input = null)
        {
            Read_Delay.Enqueue(CustomMethods.Read(input));
            if (!Reading)
            {
                Reading = true;
                BattleSystem.DelayInput(Read_Delay.Dequeue());
            }
        }
        [Description("魔力改变")]
        public static bool MagicPower_Change(this BattleChar MainChar, int Num = 1)
        {
            Buff buff = MainChar?.BuffReturn("B_Koakuma_P");
            if (Num > 0)
            {
                if (buff != null)
                {
                    (buff as B_Koakuma_P)?.Magic_Power_Change(Num);
                }
                else
                {
                    (MainChar.BuffAdd("B_Koakuma_P", MainChar) as B_Koakuma_P)?.Magic_Power_Change(Num);
                }
                return true;
            }
            else
            {
                if (buff != null)
                {
                    if (MainChar?.MagicPower_Check(-Num) ?? false)
                    {
                        (buff as B_Koakuma_P)?.Magic_Power_Change(Num);
                        return true;
                    }
                }
            }
            return false;
        }
        [Description("魔力检测")]
        public static bool MagicPower_Check(this BattleChar MainChar, int Num)
        {
            Buff buff = MainChar?.BuffReturn("B_Koakuma_P");
            if (buff != null)
            {
                return (buff as B_Koakuma_P).Magic_Power_Check(Num);
            }
            else
            {
                return false;
            }
        }
        [Description("魔力检测")]
        public static int MagicPower_Count(this BattleChar MainChar)
        {
            Buff buff = MainChar?.BuffReturn("B_Koakuma_P");
            if (buff != null)
            {
                return (buff as B_Koakuma_P).Magic_Power_Count();
            }
            else
            {
                return 0;
            }
        }
        [Description("角色属性计算（仅限友军，只能在战斗中使用），ExceptBuff为想排除的增益，ExceptAllBuff为是否排除所有buff")]
        public static Stat GetStat_Koakuma(this BattleChar MainChar, bool ExceptAllBuff, List<string> ExceptBuff)
        {
            Stat G_get_stat = MainChar.Info.OriginStat;
            Stat stat = new Stat();
            PerStat perStat = new PerStat();
            //stat += PlayData.TSavedata.PartyPlusStat;
            G_get_stat += MainChar.Info.AllyLevelPlusStat(0);
            stat += PlayData.TSavedata.PartyPlusStat;
            if (PlayData.TSavedata.SpRule != null)
            {
                stat += PlayData.TSavedata.SpRule.PlusStat;
            }
            foreach (Item_Passive item_Passive in PlayData.Passive)
            {
                if (item_Passive != null)
                {
                    stat += item_Passive.ItemScript.PlusStat;
                    perStat += item_Passive.ItemScript.PlusPerStat;
                    stat.PlusDiscard = 0;
                    stat.PlusDraw = 0;
                    stat.MPR = 0;
                    stat.spd = 0;
                }
            }
            if (PlayData.TSavedata.HopeModeLevel == 1)
            {
                perStat.MaxHP += 50;
                stat.hit += 10f;
            }
            else if (PlayData.TSavedata.HopeModeLevel == 2)
            {
                perStat.MaxHP += 66;
                perStat.Damage += 25;
                perStat.Heal += 25;
                stat.hit += 10f;
            }
            else if (PlayData.TSavedata.HopeModeLevel == 3)
            {
                perStat.MaxHP += 100;
                perStat.Damage += 33;
                perStat.Heal += 33;
                stat.hit += 10f;
            }
            for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
            {
                if (PlayData.TSavedata.Party[i] != null && PlayData.TSavedata.Party[i].Equip != null)
                {
                    for (int j = 0; j < PlayData.TSavedata.Party[i].Equip.Count; j++)
                    {
                        if (MainChar.Info.GetData != null && PlayData.TSavedata.Party[i].Equip[j] != null)
                        {
                            (PlayData.TSavedata.Party[i].Equip[j] as Item_Equip).ItemScript.EquipPlusStat_Team(MainChar.Info, ref stat, ref perStat);
                        }
                    }
                }
            }
            if (!ExceptAllBuff && MainChar.Info.Passive != null)
            {
                stat += MainChar.Info.Passive.PlusStat;
                perStat += MainChar.Info.Passive.PlusPerStat;
            }
            for (int k = 0; k < MainChar.Info.Equip.Count; k++)
            {
                if (MainChar.Info.Equip[k] != null && MainChar.Info.Equip[k] is Item_Equip)
                {
                    Item_Equip item_Equip = MainChar.Info.Equip[k] as Item_Equip;
                    if (item_Equip.ItemScript.MyChar == null)
                    {
                        item_Equip.ItemScript.MyChar = MainChar.Info;
                        item_Equip.Curse.MyChar = MainChar.Info;
                        item_Equip.Curse.Init();
                    }
                    item_Equip.ItemScript.MyChar = MainChar.Info;
                    if (!item_Equip.InitFlag)
                    {
                        item_Equip.ItemScript.Init();
                        item_Equip.InitFlag = true;
                    }
                    stat += item_Equip.ItemScript.PlusStat;
                    stat += item_Equip.Enchant.EnchantData.PlusStat;
                    stat += item_Equip.Curse.PlusStat;
                    perStat += item_Equip.ItemScript.PlusPerStat;
                    perStat += item_Equip.Enchant.EnchantData.PlusPerStat;
                    perStat += item_Equip.Curse.PlusPerStat;
                    item_Equip._Isidentify = true;
                    if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SixSixSix) != null && item_Equip.IsCurse)
                    {
                        stat.atk += 2f;
                        stat.reg += 2f;
                        stat.DeadImmune += 25;
                    }
                }
            }
            if (MainChar.Info.Hp <= 0)
            {
                stat.AggroPer += 20;
            }
            if (!ExceptAllBuff && MainChar != null && !MainChar.NullCheck)
            {
                foreach (Buff buff in MainChar.Buffs)
                {
                    if (!ExceptBuff.Contains(buff.BuffData.Key))
                    {
                        stat += buff.PlusStat;
                        stat += buff.ExtraPlusStat;
                        perStat += buff.PlusPerStat;
                        perStat += buff.ExtraPlusPerStat;
                    }
                }
            }
            stat.atk += Misc.PerToNum(G_get_stat.atk, (float)perStat.Damage);
            stat.reg += Misc.PerToNum(G_get_stat.reg, (float)perStat.Heal);
            stat.maxhp += (int)Misc.PerToNum((float)G_get_stat.maxhp, (float)perStat.MaxHP);
            G_get_stat += stat;
            G_get_stat = Character.StatC(G_get_stat);
            return G_get_stat;
        }
        public static Stat GetStat_Koakuma(this BattleChar MainChar, string ExceptBuff)
        {
            List<string> BuffList = new List<string>
            {
                ExceptBuff
            };
            return GetStat_Koakuma(MainChar, false, BuffList);
        }
        public static Stat GetStat_Koakuma(this BattleChar MainChar, bool ExceptAllBuff = false)
        {
            return GetStat_Koakuma(MainChar, ExceptAllBuff, null);
        }
        [Description("Stat之间取大（按主观判断）")]
        public static Stat Stat_Max(Stat A, Stat B)
        {
            Stat result = new Stat
            {
                AggroPer = Math.Max(A.AggroPer, B.AggroPer),
                atk = Math.Max(A.atk, B.atk),
                reg = Math.Max(A.reg, B.reg),
                maxhp = Math.Max(A.maxhp, B.maxhp),
                cri = Math.Max(A.cri, B.cri),
                crihit = Math.Min(A.crihit, B.crihit),
                CRIGetDMG = Math.Min(A.CRIGetDMG, B.CRIGetDMG),
                PlusCriDmg = Math.Max(A.PlusCriDmg, B.PlusCriDmg),
                PlusCriHeal = Math.Max(A.PlusCriHeal, B.PlusCriHeal),
                def = Math.Max(A.def, B.def),
                dod = Math.Max(A.dod, B.dod),
                hit = Math.Max(A.hit, B.hit),
                DeadImmune = Math.Max(A.DeadImmune, B.DeadImmune),
                HEALTaken = Math.Max(A.HEALTaken, B.HEALTaken),
                DMGTaken = Math.Min(A.DMGTaken, B.DMGTaken),
                Penetration = Math.Max(A.Penetration, B.Penetration),
                HIT_CC = Math.Max(A.HIT_CC, B.HIT_CC),
                HIT_DEBUFF = Math.Max(A.HIT_DEBUFF, B.HIT_DEBUFF),
                HIT_DOT = Math.Max(A.HIT_DOT, B.HIT_DOT),
                RES_CC = Math.Max(A.RES_CC, B.RES_CC),
                RES_DEBUFF = Math.Max(A.RES_DEBUFF, B.RES_DEBUFF),
                RES_DOT = Math.Max(A.RES_DOT, B.RES_DOT),
                MPR = Math.Max(A.MPR, B.MPR),
                spd = Math.Max(A.spd, B.spd),
            };
            return result;
        }
        [Description("获取一个角色的所有专属技能")]
        public static List<Skill> GetSkill_Koakuma(this BattleChar MainChar, BattleChar User = null)
        {
            List<Skill> list = new List<Skill>();
            List<GDESkillData> list2 = new List<GDESkillData>();
            foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
            {
                if (gdeskillData.User == MainChar.Info.KeyData)
                {
                    list2.Add(gdeskillData);
                }
            }
            if (list2.Count > 0)
            {
                foreach (GDESkillData gdeskillData2 in list2)
                {
                    if (gdeskillData2 != null && !gdeskillData2.KeyID.IsNullOrEmpty())
                    {
                        Skill skill = Skill.TempSkill(gdeskillData2.KeyID, MainChar, BattleSystem.instance.AllyTeam).CloneSkill(false, User);
                        list.Add(skill);
                    }
                }
            }
            return list;
        }
        [Description("敌人的魔法书技能")]
        public static List<string> MagicBook_EnemySkill = new List<string>()
        {
            "S_Koakuma_Boss_P_0", "S_Koakuma_Boss_P_1",
            "S_Koakuma_Boss_P_2", "S_Koakuma_Boss_P_3",
            "S_Koakuma_Boss_P_4", "S_Koakuma_Boss_P_5",
            "S_Koakuma_Boss_P_6", "S_Koakuma_Boss_P_7",
            "S_Koakuma_Boss_P_8", "S_Koakuma_Boss_P_9",
            "S_Koakuma_Boss_P_10", "S_Koakuma_Boss_P_11",
            "S_Koakuma_Boss_P_12"
        };
        [Description("替换BOSS存盘")]
        public static CV_Koakuma_Boss GetFairyGameData()
        {
            CV_Koakuma_Boss replace = PlayData.TSavedata.GetCustomValue<CV_Koakuma_Boss>();
            if (replace == null)
            {
                replace = new CV_Koakuma_Boss();
                PlayData.TSavedata.AddCustomValue(replace);
            }
            return replace;
        }
        [Description("放逐技能，无论它在哪里")]
        public static void Except_Koakuma(this Skill skill)
        {
            if (skill.GetIsSkillinDeck)
            {
                BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skill);
            }
            else if (skill.GetIsSkillinUsedDeck)
            {
                BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill);
            }
            else if (skill.GetIsSkillinHand)
            {
                skill.Except(); 
                BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
            }
        }
    }
}