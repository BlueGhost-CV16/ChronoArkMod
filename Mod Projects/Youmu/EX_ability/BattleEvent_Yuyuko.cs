using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Youmu
{
    public class BattleEvent_Yuyuko : PassiveBase, IP_SomeOneDead, IP_BattleEnd, IP_EnemyAwake, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            occupiedPositions.Clear();
            StopBattle = false;
        }
        public BattleEvent_Yuyuko()
        {
            occupiedPositions.Clear();
            StopBattle = false;
        }
        private IEnumerator Del1()
        {
            yield return new WaitForSeconds(0.1f);
            for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
            {
                if (BattleSystem.instance.EnemyTeam.AliveChars[i].Info.KeyData != "Yuyuko")
                {
                    BattleSystem.instance.EnemyTeam.AliveChars[i].Dead();
                }
            }
        }
        public void SomeOneDead(BattleChar DeadChar)
        {
            Yuyuko_Position yuyuko_Position = occupiedPositions.Find((Yuyuko_Position i) => i.Enemy == DeadChar);
            if (yuyuko_Position != null)
            {
                occupiedPositions.Remove(yuyuko_Position);
            }
            if (StopBattle)
            {
                BattleSystem.DelayInputAfter(Del1());
            }
        }
        public void BattleEnd()
        {
            occupiedPositions.Clear();
            Boss = null;
            MainP = null;
            StopBattle = false;
        }
        public bool EnemyCheck(BattleChar Enemy)
        {
            bool result = true;
            if (MainP != null)
            {
                if (BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == "Enemy_Yuyuko_Ghost").Count > 8)
                {
                    Enemy.Dead();
                    result = false;
                }
            }
            return result;
        }
        public void EnemyAwake(BattleChar Enemy)
        {
            if (StopBattle)
            {
                Enemy.Dead();
                return;
            }
            if (EnemyCheck(Enemy))
            {
                if (MainP != null && MainP.Phase != 3)
                {
                    int num = 0;
                    for (num = 0; num < 8 && occupiedPositions.Any((Yuyuko_Position i) => i.PosNum == num); num++)
                    {
                    }
                    occupiedPositions.Add(new Yuyuko_Position
                    {
                        Enemy = Enemy,
                        PosNum = num
                    });
                }
            }
            BattleSystem.DelayInputAfter(Del(Enemy));
        }
        private IEnumerator Del(BattleChar Enemy)
        {
            yield return EnemyCheck(Enemy);
            yield return new WaitForFixedUpdate();
            EX_ability_Youmu.PositionChange(null);
        }
        public void Turn()
        {
            BattleSystem.instance.AllyTeam.WaitCount++;
            //BattleSystem.instance.AllyTeam.WaitCount++;
            if (BattleSystem.instance.TurnNum == 1)
            {
                StopBattle = false;
            }
            EX_ability_Youmu.PositionChange(null);
        }
        public static BattleChar Boss;
        public static B_Yuyuko_P MainP;
        public static bool StopBattle;
        public static bool LunaticMode;
        public static List<Yuyuko_Position> occupiedPositions = new List<Yuyuko_Position>();
    }
}
