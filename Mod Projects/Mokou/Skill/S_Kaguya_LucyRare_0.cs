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
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
namespace Mokou
{
	/// <summary>
	/// 「永夜归返　-世间开明-」
	/// 将所记录下来的一切都还原成记录时的状态。
	/// </summary>
    public class S_Kaguya_LucyRare_0:Skill_Extended
    {
        public bool RecordCheck()
        {
            if (this.Record == null && BattleSystem.instance != null)
            {
                this.Record = (BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>() as BV_Kaguya_LucyRare_Record);
            }
            return this.Record != null;
        }
        public override void Init()
        {
            base.Init();
            this?.RecordCheck();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BattleSystem.instance != null && this.RecordCheck())
            {
                foreach (BattleChar battleChar in BattleSystem.instance?.AllyTeam.Chars)
                {
                    if (!battleChar.IsLucyNoC)
                    {
                        foreach (Buff buff in battleChar?.GetBuffs(BattleChar.GETBUFFTYPE.ALL, false, false))
                        {
                            //Debug.Log("清除所有友军的状态");
                            if (buff.StackInfo.Count != 0 && !buff.IsHide && !buff.BuffData.Cantdisable)
                            {
                                battleChar?.BuffRemove(buff.BuffData.Key, false);
                            }
                        }
                    }
                }
                BattleSystem.instance.AllyTeam.AP = Record.Record_AP;
                for (int i = 0; i < Record.Record_Ally.Count; i++)
                {
                    //Debug.Log("循环1次");
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
                    {
                        if (battleChar.Info.KeyData == Record.Record_Ally[i][0])
                        {
                            //Debug.Log("找到对应的角色");
                            //Debug.Log(battleChar.Info.KeyData);
                            if (Record.Record_Ally[i][3] == "Dead")
                            {
                                battleChar.IsDead = true;
                                //Debug.Log("死人");
                            }
                            else if (Record.Record_Ally[i][3] == "Alive")
                            {
                                if (battleChar.IsDead == true)
                                {
                                    BattleSystem.DelayInput(this.Revive(battleChar));
                                    //battleChar.IsDead = false;
                                    //foreach (Skill skill in battleChar.Skills)
                                    //{
                                    //    if (skill.isExcept)
                                    //    {
                                    //        this.BChar.MyTeam.Skills_Deck?.Add(skill);
                                    //    }
                                    //    else
                                    //    {
                                    //        this.BChar.MyTeam.Skills_UsedDeck?.Add(skill);
                                    //    }
                                    //}
                                }
                                //Debug.Log("活人");
                            }
                            if (Record.Record_Ally[i][4] == "UI_ON")
                            {
                                (battleChar as BattleAlly).UI.gameObject?.SetActive(true);
                            }
                            else if (Record.Record_Ally[i][4] == "UI_OFF")
                            {
                                (battleChar as BattleAlly).UI.gameObject?.SetActive(false);
                            }
                            if (Convert.ToInt32(Record.Record_Ally[i][1]) > battleChar.Info.get_stat.maxhp)
                            {
                                battleChar.Recovery = battleChar.Info.get_stat.maxhp;
                            }
                            else
                            {
                                battleChar.Recovery = Convert.ToInt32(Record.Record_Ally[i][1]);
                            }
                            //Debug.Log("调整体力极限");
                            if (Convert.ToInt32(Record.Record_Ally[i][2]) > battleChar.Info.get_stat.maxhp)
                            {
                                battleChar.HP = battleChar.Info.get_stat.maxhp;
                            }
                            else
                            {
                                battleChar.HP = Convert.ToInt32(Record.Record_Ally[i][2]);
                            }
                            //Debug.Log("调整血量");
                            int num = 0;
                            foreach (Buff item in Record.Record_Buff[i])
                            {
                                if (!item.Usestate_L.IsDead)
                                {
                                    BattleSystem.DelayInput(BuffAdd(battleChar, item.BuffData.Key, item.Usestate_L, Record.Record_Buff_HP[i][num]));
                                    //battleChar?.BuffAdd(item.BuffData.Key, item.Usestate_L);
                                    //Debug.Log("调整BUFF");
                                    //if (Record.Record_Buff_HP[i][num] != 0)
                                    //{
                                    //    battleChar.BuffReturn(item.BuffData.Key, false).BarrierHP += Record.Record_Buff_HP[i][num];
                                    //}
                                }
                                else
                                {
                                    BattleSystem.DelayInput(BuffAdd(battleChar, item.BuffData.Key, BattleSystem.instance.AllyTeam.LucyChar, Record.Record_Buff_HP[i][num]));
                                    //battleChar?.BuffAdd(item.BuffData.Key, BattleSystem.instance.AllyTeam.LucyChar);
                                    //Debug.Log("调整BUFF");
                                    //if (Record.Record_Buff_HP[i][num] != 0)
                                    //{
                                    //    battleChar.BuffReturn(item.BuffData.Key, false).BarrierHP += Record.Record_Buff_HP[i][num];
                                    //}
                                }
                                num++;
                            }
                            foreach (Buff item in Record.Record_Debuff[i])
                            {
                                if (!item.Usestate_L.IsDead)
                                {
                                    BattleSystem.DelayInput(BuffAdd(battleChar, item.BuffData.Key, item.Usestate_L, Record.Record_Buff_HP[i][num]));
                                    //battleChar?.BuffAdd(item.BuffData.Key, item.Usestate_L);
                                    //Debug.Log("调整Debuff");
                                }
                                else
                                {
                                    BattleSystem.DelayInput(BuffAdd(battleChar, item.BuffData.Key, BattleSystem.instance.AllyTeam.LucyChar, Record.Record_Buff_HP[i][num]));
                                    //battleChar?.BuffAdd(item.BuffData.Key, BattleSystem.instance.AllyTeam.LucyChar);
                                }
                            }
                        }
                    }
                }
                BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>().BV_Kaguya_LucyRare_Clear();
                //BattleSystem.instance?.AllyTeam.LucyAlly.BuffReturn("B_Kaguya_LucyRare_Record", true).SelfDestroy();
            }
        }
        public IEnumerator Revive(BattleChar battleChar)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            battleChar.IsDead = false;
            battleChar.Heal(this.BChar, 15f, false, true, null);
            List<Skill> list = new List<Skill>();
            for (int i = 0; i < battleChar.Skills.Count; i++)
            {
                list.Add(battleChar.Skills[i].CloneSkill(Perfect: false, battleChar, battleChar.Skills[i].AllExtendeds));
            }
            foreach (Skill skill in list)
            {
                BattleSystem.DelayInput(DeckToUsedDeck(skill));
                BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(skill);
            }
            yield return new WaitForFixedUpdate();
            yield break;
        }
        public IEnumerator DeckToUsedDeck(Skill sk)
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(BattleSystem.instance.ActWindow.Skillwin.DrawParticle, (Transform)(object)BattleSystem.instance.ActWindow.Skillwin.StartPos);
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.SetParent(((Component)BattleSystem.instance.MainUICanvas).transform);
            TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Path, PathOptions>>(ShortcutExtensions.DOPath(gameObject.transform, Misc.GetQuadraticBezierPointsRight(gameObject.transform.position, ((Component)BattleSystem.instance.ActWindow.Skillwin.WastePos).transform.position, UnityEngine.Random.Range(3f, 6f)), 0.25f, (PathType)0, (PathMode)1, 10, (Color?)null), (Ease)4);
            if (sk.MySkill.User == "Lucy" || sk.MySkill.Rare)
            {
                gameObject.GetComponent<CardAniParticle>().ColorChangeRed();
            }
            else if (sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || sk.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
            {
                gameObject.GetComponent<CardAniParticle>().ColorChangeWhite();
            }
            else
            {
                gameObject.GetComponent<CardAniParticle>().ColorChangeYello();
            }
            yield return (object)new WaitForSeconds(0.04f);
        }
        public IEnumerator BuffAdd(BattleChar Addeder, string key, BattleChar Usestate_L, int HP = 0)
        {
            yield return null;
            Addeder.BuffAdd(key, Usestate_L);
            if (HP > 0)
            {
                Addeder.BuffReturn(key).BarrierHP += HP;
            }
            yield break;
        }
        public BV_Kaguya_LucyRare_Record Record;
    }
}