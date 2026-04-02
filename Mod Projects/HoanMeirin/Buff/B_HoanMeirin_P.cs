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
namespace HoanMeirin
{
    /// <summary>
    /// 睡眠
    /// 无法行动。
    /// 受到攻击后解除。
    /// </summary>
    public class B_HoanMeirin_P : Buff, IP_DamageTakeFinalOnlyHP//, IP_DamageTake
    {
        BV_HoanMeirin_EX MainP;
        public override void Init()
        {
            base.Init();
            this.PlusStat.Stun = true;
            this.PlusStat.dod = 15f;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_HoanMeirin_EX());
                }
                MainP = BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>();
            }
        }
        //public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        //{
        //    if (this.BChar.BuffFind("B_HoanMeirin_6_T"))
        //    {
        //        this.BChar.BuffReturn("B_HoanMeirin_6_T").SelfStackDestroy();
        //    }
        //    else
        //    {
        //        this.SelfDestroy();
        //    }
        //}
        public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        {
            if (this.BChar.BuffFind("B_HoanMeirin_6_T"))
            {
                this.BChar.BuffReturn("B_HoanMeirin_6_T").SelfStackDestroy();
            }
            else
            {
                this.SelfDestroy();
            }
        }
        public override void BuffOneAwake()
        {
            base.BuffOneAwake();
            if (this.BChar.Info.KeyData == "HoanMeirin")
            {
                this.sprite = this.BChar.UI.CharImage.GetComponent<Image>().sprite;
                BattleSystem.DelayInput(this._ImageChange("sleep", !MainP.Dia_sleep));
                MainP.Dia_sleep = true;
            }
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (this.BChar.Info.KeyData == "HoanMeirin")
            {
                //BattleSystem.DelayInput(this._ImageChange("normal", !MainP.Dia_normal));
                this.BChar.UI.CharImage.GetComponent<Image>().sprite = this.sprite;
                MainP.Dia_normal = true;
            }
        }
        private IEnumerator _ImageChange(string type, bool Text)
        {
            this.ImageChange(type);
            //if (Text)
            //{
            //    yield return BattleText.InstBattleTextAlly_Co(this.BChar,
            //  ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/HoanMeirin_" + type), false);
            //}
            yield return null;
        }
        private void ImageChange(string type)
        {
            //string text = "Assets/Meirin/HoanMeirin_" + type + ".prefab";
            //if (ModManager.getModInfo("HoanMeirin").assetInfo.GetAssetBundle("meirin_main").Contains(text))
            //{
            //    string text2 = ModManager.getModInfo("HoanMeirin").assetInfo.ObjectFromAsset<GameObject>("meirin_main", text);
            //    this.BChar.Info.GetData.FaceOriginChar_Path = text2;
            //    this.BChar.Info.GetData.BattleChar_Path = text2;
            //}
            GDEImageDatasData gdeimageDatasData = new GDEImageDatasData(this.Dict[type]);
            AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, this.BChar.UI.CharImage.GetComponent<Image>());
        }
        public Dictionary<string, string> Dict = new Dictionary<string, string>
        {
            {
                "sleep",
                "HoanMeirin_Image0"
            },
            {
                "normal",
                "HoanMeirin_Image1"
            }
        };
        private Sprite sprite;
    }
}