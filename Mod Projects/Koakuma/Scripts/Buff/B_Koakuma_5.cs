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
using Spine;
namespace Koakuma
{
    /// <summary>
    /// 小恶魔的支援  
    /// 生成属于该角色的技能时，解除1层该增益并给予那个技能随机强化。
    /// </summary>
    public class B_Koakuma_5 : Buff, IP_Draw
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (NotDraw && Drawskill.Master == this.BChar && Drawskill.IsCreatedInBattle && !Drawskill.Enforce)
            {
                this.SelfStackDestroy();
                Skill_Extended skill_Extended = PlayData.GetBattleEnforce(Drawskill).Random(this.BChar.GetRandomClass().Main);
                if (skill_Extended != null)
                {
                    Drawskill.ExtendedAdd_Battle(skill_Extended);
                    Drawskill.MyButton.InputData(Drawskill);
                }
            }
            yield return new WaitForFixedUpdate();
        }
    }
}