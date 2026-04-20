using UnityEngine;
using System;

/// <summary>
/// 戦闘に参加するキャラクターの基底クラス。
/// プレイヤー・敵共通のステータスと攻撃・回復処理を持つ。
/// </summary>
public class Character
{
    const bool DEBUG_LOG = true;

    /// <summary>表示名</summary>
    public string Name{get; private set;}

    /// <summary>キャラクター種別（プレイヤー / 敵）</summary>
    public CharacterType Type{get; private set;}

    /// <summary>最大HP</summary>
    public int MaxHp{get; private set;}

    /// <summary>現在のHP（0 ～ MaxHp）</summary>
    public int CurrentHp{get; private set;}

    /// <summary>攻撃力（攻撃時のダメージ量・回復時の回復量に使用）</summary>
    public int Attack{get; private set;}

    /// <summary>
    /// キャラクターを生成する。
    /// </summary>
    /// <param name="name">表示名</param>
    /// <param name="type">種別</param>
    /// <param name="maxHp">最大HP</param>
    /// <param name="attack">攻撃力</param>
    public Character(string name, CharacterType type, int maxHp, int attack)
    {
        Name = name;
        Type = type;
        MaxHp = maxHp;
        CurrentHp = maxHp;
        Attack = attack;
    }

    /// <summary>
    /// damage 分のダメージを受ける。
    /// 子クラスでオーバーライドして、ダメージの種類に応じて処理を追加する。
    /// </summary>
    /// <param name="damage">受けるダメージ</param>
    public virtual void ReceiveDamage(int damage)
    {
        this.CurrentHp -= damage;
        ClampCurrentHp(this);

#if UNITY_EDITOR
if(DEBUG_LOG) Debug.Log($"{Name} が {damage} のダメージを受けた！ 残りHP: {CurrentHp}");
#endif
    }

    /// <summary>
    /// heal 分の回復を受ける。
    /// </summary>
    /// <param name="heal">回復量</param>
    public virtual void ReceiveHeal(int heal)
    {
        this.CurrentHp += heal;
        ClampCurrentHp(this);

#if UNITY_EDITOR
if(DEBUG_LOG) Debug.Log($"{Name} が {heal} の回復を受けた！ 残りHP: {CurrentHp}");
#endif
    }

    /// <summary>
    /// 現在HPが 0 以下（死亡）かどうかを返す。
    /// </summary>
    public bool IsDead()
    {
        return CurrentHp <= 0;
    }

    /// <summary>
    /// 対象の currentHp を 0 ～ maxHp の範囲に収める。
    /// </summary>
    static void ClampCurrentHp(Character target)
    {
        target.CurrentHp = Mathf.Clamp(target.CurrentHp, 0, target.MaxHp);
    }
}

/// <summary>
/// キャラクターの種別。
/// </summary>
public enum CharacterType
{
    Player,
    Enemy,
}
