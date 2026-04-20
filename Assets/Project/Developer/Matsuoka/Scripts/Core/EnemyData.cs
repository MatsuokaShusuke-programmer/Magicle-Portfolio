using UnityEngine;

/// <summary>
/// Enemyを管理するデータ
/// </summary>
[CreateAssetMenu(
    fileName = "EnemyData",
    menuName = "ScriptableObjects/EnemyData"
)]
public class EnemyData : ScriptableObject
{
    [Tooltip("名前\n"+
        "プログラムでは使わない")]
    [SerializeField]
    string _name;

    [Header("ステータス")]
    public int Level = 1;
    public int MaxHP = 10;
    public int Damage = 1;
    public int CT = 5;
}
