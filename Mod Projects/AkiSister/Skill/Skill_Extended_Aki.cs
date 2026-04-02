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
    public class Skill_Extended_Aki : Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            base.BattleStartDeck(Skills_Deck);
            if (BattleSystem.instance.GetBattleValue<BV_AkiSister_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_AkiSister_EX());
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
    }
}
