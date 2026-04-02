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
using BasicMethods;
using System.Xml.Serialization;
namespace Koakuma
{
    /// <summary>
    /// 亡灵之书
    /// Passive:残世的回响
    /// 固定技能替换为「谜之魔法书·改」。
    /// </summary>
    public class P_Koakuma_Doll : Passive_Char
    {
        [XmlIgnore]
        public BattleChar master = new BattleChar();
        private Stat masterStat = default(Stat);
        public Stat GetStatOfMaster => masterStat;
        public void DollAwake(BattleChar User)
        {
            this.master = User;
            this.masterStat = User.GetStat_Koakuma(true);
            PassiveStatSet(master);
            BattleSystem.DelayInput(this.PassiveAwake());
        }
        public IEnumerator PassiveAwake()
        {
            List<string> list = new List<string>();
            list.AddRange(GetSelfBuff());
            foreach (string str in list)
            {
                if (!BChar.BuffFind(str))
                {
                    BChar.BuffAdd(str, BChar);
                }
            }
            BChar.Recovery = BChar.HP;
            yield break;
        }
        public virtual List<string> GetSelfBuff()
        {
            return new List<string>();
        }
        public virtual void PassiveStatSet(BattleChar battlechar)
        {
            this.MyChar.OriginStat = this.masterStat;
            this.MyChar.Hp = this.MyChar.OriginStat.maxhp;
        }
    }
}