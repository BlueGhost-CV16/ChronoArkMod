using ChronoArkMod;
using Dialogical;
using GameDataEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using UnityEngine;

namespace CirnoAndDaiyousei
{
    [DisallowMultipleComponent]
    public class LettyWhiterockBossEvent : MonoBehaviour
    {
        [XmlIgnore]
        public static LettyWhiterockBossEvent Instacne { get; private set; }
        public bool RewardGetsOnes { get; set; }
        public GameObject LettyWhiterockEvent { get; set; }
        //public void Awake()
        //{
        //    if (JibrilBossEvent.Instacne == null)
        //    {
        //        JibrilBossEvent.Instacne = this;
        //        return;
        //    }
        //    UnityEngine.Object.DestroyImmediate(base.gameObject);
        //}
        public void GiveGift()
        {
            if (!this.RewardGetsOnes)
            {
                //Debug.Log("EnterBattle");
                InventoryManager.Reward(ItemBase.GetItem("LettyWhiterockGift"));
                this.RewardGetsOnes = true;
                //FieldSystem.instance.BattleStart(new GDEEnemyQueueData(Keys.EnemyQueue_JibrilBoss), GDEItemKeys.BattleMaps_BattleMap_Beach, true, false, "", "", false);
            }
            LettyWhiterockEvent.transform.Find("EventObject").GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(ModManager.getModInfo("CirnoAndDaiyousei")
                  .assetInfo.ObjectFromAsset<DialogueTree>("cirnoanddaiyouseiunityassetbundle", "Assets/ModAssets/ModDialogues/CirnoAndDaiyousei_LettyEventOnes.asset"), AddressableLoadManager.ManageType.None);
        }
    }
}
