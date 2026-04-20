using DG.Tweening;
using System.Collections;
using UnityEngine;

/// <summary>
/// 敵キャラクター。
/// 一定間隔でターゲットに自動攻撃するコルーチンと、ポーズ対応を持つ。
/// </summary>
public class Enemy : Character
{
    const bool DEBUG_LOG = true;

    /// <summary>攻撃する間隔（秒）</summary>
    public float AttackInterval;

    /// <summary>敵の属性（カードの属性を流用）</summary>
    public CardType EnemyType;

    /// <summary>経験値</summary>
    public int Exp;

    /// <summary>ポーズ中は攻撃タイマーが進まない</summary>
    public bool IsPaused;

    public GameObject EnemyPrefab;
    public GameObject Instance { get; private set; }

    private EnemyView _view;

    /// <summary>カウンターウィンドウの猶予時間（秒）</summary>
    public float CounterWindowDuration = 1.0f;

    /// <summary>現在カウンターウィンドウ中かどうか</summary>
    public bool IsCounterWindow { get; private set; } = false;

    public System.Action<int, int> OnDamaged; // (currentHp, maxHp)

    public bool IsBoss;

    /// <summary>
    /// 敵を生成する。
    /// </summary>
    /// <param name="name">表示名</param>
    /// <param name="type">種別（通常は CharacterType.Enemy）</param>
    /// <param name="maxHp">最大HP</param>
    /// <param name="attack">攻撃力</param>
    /// <param name="attackInterval">攻撃間隔（秒）</param>
    /// <param name="enemyType">敵の属性</param>
    /// <param name="exp">敵の経験値</param>
    /// <param name="enemyPrefab">敵のPrefab</param>
    public Enemy(string name, CharacterType type, int maxHp, int attack,
        float attackInterval, CardType enemyType, int exp, GameObject enemyPrefab)
        : base(name, type, maxHp, attack)
    {
        AttackInterval = attackInterval;
        EnemyType = enemyType;
        Exp = exp;
        EnemyPrefab = enemyPrefab;
    }

    /// <summary>
    /// 指定したターゲットへ、attackInterval 秒ごとに攻撃し続けるコルーチン。
    /// カウントダウン終了後に猶予ウィンドウが発生し、その間に相性のいい魔法でキャンセル可能。
    /// 自分またはターゲットが死亡するか、外部で StopCoroutine されるまで続く。
    /// </summary>
    /// <param name="target">攻撃対象</param>
    /// <param name="power">攻撃力</param>
    /// <returns>コルーチン用 IEnumerator</returns>
    public IEnumerator AttackCoroutine(Character target, int power)
    {
#if UNITY_EDITOR
        if (DEBUG_LOG) Debug.Log($"{Name} が {target.Name} を攻撃開始！");
#endif
        while (true)
        {
            if (ShouldStopAttacking(target)) yield break;

            // カウントダウン
            float timer = 0f;
            while (timer < AttackInterval)
            {
                if (ShouldStopAttacking(target)) yield break;
                if (!IsPaused)
                {
                    timer += Time.deltaTime;
                    _view?.UpDateCountdown(timer, AttackInterval);
                }
                yield return null;
            }

            // 猶予ウィンドウ開始
            IsCounterWindow = true;
            _view?.ShowCounterWindow(true);
#if UNITY_EDITOR
            if (DEBUG_LOG) Debug.Log($"{Name} カウンターウィンドウ開始！");
#endif
            float windowTimer = 0f;
            while (windowTimer < CounterWindowDuration && IsCounterWindow)
            {
                if (ShouldStopAttacking(target)) yield break;
                if (!IsPaused) windowTimer += Time.deltaTime;
                yield return null;
            }

            if (IsCounterWindow)
            {
                // 時間切れ → 攻撃する
                IsCounterWindow = false;
                _view?.ShowCounterWindow(false);
                target.ReceiveDamage(power);
                DamageEffect.Ins?.PlayEffect(EnemyType);
#if UNITY_EDITOR
                if (DEBUG_LOG) Debug.Log($"{Name} が {target.Name} を攻撃！ 残りHP: {target.CurrentHp}");
#endif
            }
            // IsCounterWindow=false（キャンセル済み）なら何もせず次のループへ
        }
    }

    /// <summary>
    /// カウンター成功時に外から呼ぶ。攻撃をキャンセルする。
    /// </summary>
    public void CancelAttack()
    {
        IsCounterWindow = false;
        _view?.ShowCounterWindow(false);

        SoundManager.Ins.PlayOneShotSE(35);

        // シェイク追加
        if (Instance != null)
        {
            Instance.transform
                .DOShakePosition(0.5f, strength: 1.5f, vibrato: 20)
                .SetEase(Ease.OutQuart);
        }

        Debugger.Log($"<color=cyan>{Name} の攻撃をキャンセルした！</color>");
    }

    /// <summary>
    /// ポーズ状態を切り替える。戦闘メニュー表示時に BattleManager から呼ばれる。
    /// </summary>
    public void TogglePause()
    {
        IsPaused = !IsPaused;
    }

    /// <summary>
    /// 自分またはターゲットが死亡していれば攻撃を止めるべきかどうか。
    /// </summary>
    bool ShouldStopAttacking(Character target)
    {
        return target.IsDead() || IsDead();
    }

    /// <summary>
    /// 敵が死亡したら戦闘を終了する。
    /// </summary>
    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);
        _view?.UpdateHp(CurrentHp);
        OnDamaged?.Invoke(CurrentHp, MaxHp); // 追加
        if (this.IsDead()) BattleManager.Ins.RemoveEnemy(this);
    }

    public void SetInstance(GameObject obj)
    {
        Instance = obj;
    }

    public void SetGauge(EnemyView gauge, int maxHp)
    {
        _view = gauge;
        _view.InitHp(maxHp);
    }
}