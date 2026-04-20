using UnityEngine;

/// <summary>
/// プレイヤーキャラクター。
/// 戦闘では攻撃・自分への回復を行い、BattleManager から操作される。
/// </summary>
public class Player : Character
{
    public int Level{get; private set;}
    public int Exp{get; private set;}
    public int ToNextLevelExp{get; private set;} = 100;//仮置き

    /// <summary>
    /// プレイヤーを生成する。
    /// </summary>
    /// <param name="name">表示名</param>
    /// <param name="type">種別（通常は CharacterType.Player）</param>
    /// <param name="maxHp">最大HP</param>
    /// <param name="attack">攻撃力（ダメージ・回復量）</param>
    public Player(string name, CharacterType type, int maxHp, int attack)
        : base(name, type, maxHp, attack)
    {
        Level = 1;
        Exp = 0;
    }

    /// <summary>
    /// カードを使用する。
    /// </summary>
    /// <param name="isPaused">ポーズ中かどうか</param>
    /// <param name="handIndex">使用するカードの手札インデックス</param>
    /// <param name="target">攻撃対象</param>
    public void UseCard(bool isPaused, int handIndex, Character target)
    {
        if (isPaused) return;
        CardData cardData = PlayerInventory.Instance.GetCardData(handIndex);
        PlayerInventory.Instance.ReplaceFromDeck(handIndex);
        int power = CalculatePower(cardData);

        // IsHealなら問答無用で自分を回復
        if (cardData.IsHeal)
        {
            ReceiveHeal(power);
        }
        else
        {
            BattleManager.Ins.Enemies[BattleManager.Ins.CurrentTargetIndex]
                .ReceiveDamage(power);
        }
    }

    /// <summary>
    /// カードのダメージを計算する。
    /// </summary>
    /// <param name="cardData">カードデータ</param>
    /// <returns>ダメージ</returns>
    int CalculatePower(CardData cardData)
    {
        //TODO: カードのダメージを計算する処理を追加する。
        return cardData.Damage;
    }

    /// <summary>
    /// 次のレベルに必要な経験値を計算する。
    /// </summary>
    /// <returns>次のレベルに必要な経験値</returns>
    int CalculateToNextLevelExp()
    {
        return ToNextLevelExp += Level * 10;
    }

    /// <summary>
    /// 経験値を取得する。
    /// </summary>
    /// <param name="exp">取得する経験値</param>
    public void GetExp(int exp)
    {
        if(exp < 1)
        {
            return;
        }

        Exp += exp;
        if(Exp >= ToNextLevelExp)
        {
            LevelUp();
            Debugger.Log($"<color=green>経験値獲得: {exp}");
        }
    }

    /// <summary>
    /// レベルアップする。
    /// </summary>
    void LevelUp()
    {
        Level++;
        Exp = Exp - ToNextLevelExp;
        ToNextLevelExp = CalculateToNextLevelExp();
        PlayerView.Ins?.UpdateLevel(Level);
        Debugger.Log($"<color=green>レベルアップ: {Level}");
    }

    public override void ReceiveDamage(int damage)
    {
        if(damage < 1)
        {
            return;
        }

        base.ReceiveDamage(damage);

        CameraShake.Ins.StartShake(0.25f, 1.0f, 1.0f);

        PlayerView.Ins?.UpdateHp(CurrentHp);

        if (this.IsDead()) _ = BattleManager.Ins.BattleFinishAsync(isPlayerDead: true);
    }

    public override void ReceiveHeal(int heal)
    {
        base.ReceiveHeal(heal);
        PlayerView.Ins?.UpdateHp(CurrentHp);
    }
}
