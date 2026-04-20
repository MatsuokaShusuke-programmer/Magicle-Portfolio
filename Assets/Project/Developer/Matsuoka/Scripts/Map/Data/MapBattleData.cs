using UnityEngine;

/// <summary>
/// マップのバトルを管理するデータ
/// </summary>
[CreateAssetMenu(
    fileName = "BattleData",
    menuName = "ScriptableObjects/Map/BattleData"
)]
public class MapBattleData:ScriptableObject
{
    [Tooltip("名前\n"+
        "プログラムでは使わない")]
    [SerializeField]
    string _name;

    [Header("Enemy")]
    public EnemyData[] enemyDatas = new EnemyData[1];
}
