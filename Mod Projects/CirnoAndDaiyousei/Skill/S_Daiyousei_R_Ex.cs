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
using System.Drawing.Drawing2D;
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 无名「已然忘却的妖精之乡」
	/// </summary>
    public class S_Daiyousei_R_Ex:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance.MainQueueData.Key != "Queue_LettyWhiterock")
            {
                MasterAudio.FadeBusToVolume("BGM", 0f, 1f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
                PlaySoundResult PSR = MasterAudio.PlaySound("S_Daiyousei_R_Ex", 1f, null, 0f, null, null, false, false);
                PSR.ActingVariation.SoundFinished += BGMEnd;
            }
        }
        public static void BGMEnd()
        {
            MasterAudio.StopBus("SE");
            if (BattleSystem.instance.BossBattle)
            {
                MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
            }
            else
            {
                MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 1f, 1f, null, false, false);
            }
        }
    }
}