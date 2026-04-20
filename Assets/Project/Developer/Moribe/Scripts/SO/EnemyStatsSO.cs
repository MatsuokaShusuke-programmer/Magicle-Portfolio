using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy Stats", menuName = "Enemy/Enemy Stats")]

public class EnemyStatsSO : ScriptableObject
{
    public int EnemyStatsId;
    public string EnemyName;
    public int EnemyMaxHp;
    public int EnemyAttack;
    public CardType EnemyType;
    public float EnemyAttackInterval;
    public int EnemyExp;
    public GameObject EnemyPrefab;
    public bool IsBoss;
}
