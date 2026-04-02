using ChronoArkMod;
using Dialogical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using UnityEngine;



namespace Mokou
{
    [DisallowMultipleComponent]
    public class MokouEvent_MasterSDMap1 : MonoBehaviour
    {
        [XmlIgnore]
        public static MokouEvent_MasterSDMap1 Instacne { get; private set; }
        public bool RewardGetsOnes { get; set; }
        public GameObject MokouEvent_MasterSD1 { get; set; }
        //public void Awake()
        //{
        //    if (JibrilBossEvent.Instacne == null)
        //    {
        //        JibrilBossEvent.Instacne = this;
        //        return;
        //    }
        //    UnityEngine.Object.DestroyImmediate(base.gameObject);
        //}
        public void DiaEnd()
        {
            MokouEvent_MasterSD1.transform.Find("EventObject").GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(ModManager.getModInfo("Mokou")
                  .assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4_Simple.asset"), AddressableLoadManager.ManageType.EachStage);
        }
    }
}
