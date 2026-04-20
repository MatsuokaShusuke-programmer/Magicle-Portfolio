using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New BattleSO", menuName = "Battle/BattleSO")]
public class BattleSO : ScriptableObject
{
    public int BattleId;
    public List<EnemyStatsSO> EnemyStatsList = new List<EnemyStatsSO>();

    public int CoinMin = 50;
    public int CoinMax = 500;

    public List<CardData> DropCards = new List<CardData>();
}
