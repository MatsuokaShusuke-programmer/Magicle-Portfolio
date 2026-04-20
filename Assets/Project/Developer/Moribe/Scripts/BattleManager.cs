using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 戦闘シーンの進行を管理する。
/// プレイヤー・敵の生成、ターゲット切り替え、ポーズ、死亡判定、戦闘終了処理を行う。
/// </summary>
public class BattleManager:SceneSingleton<BattleManager>
{
    const bool DEBUG_LOG = true;

    [Header("References")]
    //プレイヤー（Initialize で生成）
    public Player Player;
    //ポーズ時に表示するオプション用キャンバス
    public Canvas OptionCanvas;
    //戦闘中に表示するプレイヤー用キャンバス（攻撃・ターゲット選択など）
    public Canvas PlayerCanvas;

    [Header("Battle State")]
    [SerializeField] List<Enemy> _enemies = new List<Enemy>();

    //現在の敵リスト（読み取り専用）。UI などから参照する
    public IReadOnlyList<Enemy> Enemies => _enemies;

    //合計経験値
    int _totalExp;

    //現在選択中のターゲットのインデックス（0 以上で敵、-1 でプレイヤー）
    public int CurrentTargetIndex { get; private set; }

    //戦闘が終了したかどうか
    bool _isBattleFinished = false;

    //ポーズ中かどうか。true の間はプレイヤー操作不可・敵の攻撃タイマー停止
    [SerializeField] bool _isPaused;

    //プレイヤーをターゲットにしているときのインデックス
    const int PLAYER_TARGET_INDEX = -1;

    //敵ごとの攻撃コルーチン参照。戦闘終了・敵削除時に正しく StopCoroutine するために保持
    readonly Dictionary<Enemy, Coroutine> _enemyAttackCoroutines = new Dictionary<Enemy, Coroutine>();

    // 杉山佑輔 : ドロー枚数の変数。基本は四枚。
    [SerializeField] private int _drowHands = 4;

    [Header("Enemy Spawn Area")]
    [SerializeField] private SpriteRenderer _spawnArea;


    void Start()
    {
        PlayerInventory.Instance.HandCards.Clear();
        Initialize();
        PlayerInventory.Instance.InitializeDeck();
        PlayerInventory.Instance.DrawFromDeck(_drowHands); // HandCards確定
        MagicEvaluator.Ins.Initialize();                   // MagicEvaluator初期化
        TorchManager.Ins.Initialize();                     // TorchManager初期化

        InputManager.Ins.OnLockEnemy += ChangeTargetEnemy;
        InputManager.Ins.OnLockPlayer += ChangeTargetPlayer;

        PlayerView.Ins?.UpdateDeckCount(PlayerInventory.Instance.DeckCards.Count);
    }

    /// <summary>
    /// 戦闘の初期化。プレイヤー・敵の生成、キャンバス表示、敵の自動攻撃コルーチン開始を行う。
    /// </summary>
    void Initialize()
    {
        _totalExp = 0;
        _enemies.Clear();
        CurrentTargetIndex = 0;
        _isPaused = false;

        GetPlayer();

        PlayerView.Ins?.InitHp(Player.MaxHp);
        PlayerView.Ins?.UpdateHp(Player.CurrentHp);
        PlayerView.Ins?.UpdateLevel(Player.Level);

        var battleData = MapController.Ins.CurrentNode.BattleData;

        if(battleData == null)
        {
            Debug.LogError("BattleDataがnullです。");

            return;
        }
        CreateEnemyFromSO(battleData);

        SetCanvasActive(OptionCanvas, false);
        SetCanvasActive(PlayerCanvas, true);

        foreach (var enemy in _enemies)
        {
            var coroutine = StartCoroutine(enemy.AttackCoroutine(Player, enemy.Attack));
            _enemyAttackCoroutines[enemy] = coroutine;
        }

        UpdateEnemyArrows();
    }

    /// <summary>
    /// ターゲットを次の敵に切り替える。敵が 0 体の場合は何もしない。
    /// ボタンにアタッチ
    /// </summary>
    public void ChangeTargetEnemy()
    {
        if (_enemies.Count == 0) return;
        CurrentTargetIndex = (CurrentTargetIndex + 1) % _enemies.Count;

        UpdateEnemyArrows();
#if UNITY_EDITOR
        if (DEBUG_LOG) Debug.Log($"ターゲットを変更しました: {_enemies[CurrentTargetIndex].Name}");
#endif
    }

    /// <summary>
    /// ターゲットをプレイヤー（自分）に切り替える。回復行動用。
    /// ボタンにアタッチ
    /// </summary>
    public void ChangeTargetPlayer()
    {
        CurrentTargetIndex = PLAYER_TARGET_INDEX;

        UpdateEnemyArrows();
#if UNITY_EDITOR
        if (DEBUG_LOG) Debug.Log($"ターゲットを変更しました: {Player.Name}");
#endif
    }

    /// <summary>
    /// PlayerManager からプレイヤーを取得する。
    /// </summary>
    void GetPlayer()
    {
        if(PlayerManager.Ins.Player == null)
        {
            PlayerManager.Ins.Initialize();
        }
        Player = PlayerManager.Ins.Player;
    }

    /// <summary>
    /// 敵を戦闘から除外する。攻撃コルーチンを停止し、enemies から削除してターゲットインデックスを正規化する。
    /// </summary>
    public void RemoveEnemy(Enemy enemy)
    {
        if (_isBattleFinished) return; // ← 追加

        if (_enemyAttackCoroutines.TryGetValue(enemy, out var coroutine))
        {
            StopCoroutine(coroutine);
            _enemyAttackCoroutines.Remove(enemy);
        }

        if(enemy.Instance != null)
        {
            Destroy(enemy.Instance);
        }

        _totalExp += CalculateTotalExp(enemy);

        Debugger.Log($"<color=blue>敵を削除しました: {enemy.Name} 合計経験値: {_totalExp}");

        _enemies.Remove(enemy);
        ClampTargetIndex();

        if (enemy.IsBoss)
        {
            _ = SceneLoadingSystem.Instance.LoadSceneAsync(SceneIndex.Finish);
            return;
        }

        if (AllEnemiesDead()) _ = BattleFinishAsync();
    }

    /// <summary>
    /// currentTargetIndex を有効範囲（0 ～ enemies.Count - 1、または敵 0 体時は 0）に収める。
    /// 敵削除後に呼ぶことで範囲外参照を防ぐ。
    /// </summary>
    void ClampTargetIndex()
    {
        if (_enemies.Count == 0)
            CurrentTargetIndex = 0;
        else if (CurrentTargetIndex >= _enemies.Count)
            CurrentTargetIndex = _enemies.Count - 1;
    }

    /// <summary>
    /// 指定したキャンバスの GameObject の表示/非表示を切り替える。canvas が null の場合は何もしない。
    /// </summary>
    void SetCanvasActive(Canvas canvas, bool active)
    {
        if (canvas != null)
            canvas.gameObject.SetActive(active);
    }

    /// <summary>
    /// ポーズのオン/オフを切り替える。オプションキャンバス表示と敵の攻撃タイマー停止を連動させる。
    /// ボタンにアタッチ
    /// </summary>
    public void TogglePause()
    {
        _isPaused = !_isPaused;
        SetCanvasActive(PlayerCanvas, !_isPaused);
        SetCanvasActive(OptionCanvas, _isPaused);
        foreach (var enemy in _enemies)
            enemy.TogglePause();
#if UNITY_EDITOR
if(DEBUG_LOG) Debug.Log($"Pause: {_isPaused}");
#endif
    }


    /// <summary>
    /// 敵が 1 体もいない（全滅）かどうかを返す。
    /// </summary>
    public bool AllEnemiesDead()
    {
        return _enemies.Count == 0;
    }

    /// <summary>
    /// 敵の経験値を合計経験値に加算する。
    /// </summary>
    /// <param name="enemy">敵</param>
    /// <returns>加算した経験値</returns>
    int CalculateTotalExp(Enemy enemy)
    {
        return enemy.Exp;
    }

    /// <summary>
    /// 戦闘終了時の処理。全敵の攻撃コルーチンを停止し、テスト用キャンバスを表示する。
    /// </summary>
    public async Task BattleFinishAsync(bool isPlayerDead = false)
    {
        if (_isBattleFinished) return;
        _isBattleFinished = true;

        foreach (var kv in _enemyAttackCoroutines)
            StopCoroutine(kv.Value);
        _enemyAttackCoroutines.Clear();

        // 敗北時はGameOverシーンへ
        if (isPlayerDead)
        {
            await SceneLoadingSystem.Instance.LoadSceneAsync(SceneIndex.GameOver);
            return;
        }

        // 以下既存の勝利処理（変更なし）
        Player.GetExp(_totalExp);
        Debugger.Log($"<color=green>戦闘終了: {_totalExp} の経験値を獲得しました");

        // コインドロップ
        var battleData = MapController.Ins.CurrentNode.BattleData;
        int coins = Random.Range(battleData.CoinMin, battleData.CoinMax + 1);
        PlayerInventory.Instance.AddCoins(coins);
        Debugger.Log($"<color=yellow>コイン獲得: {coins}枚</color>");

        // カードドロップ
        if (battleData.DropCards != null && battleData.DropCards.Count > 0)
        {
            int randomIndex = Random.Range(0, battleData.DropCards.Count);
            var droppedCard = battleData.DropCards[randomIndex];
            PlayerInventory.Instance.AddCardData(droppedCard);
            PlayerInventory.Instance.InitializeDeck();
            Debugger.Log($"<color=cyan>カード獲得: {droppedCard.DisplayName}</color>");
        }

        // マップシーンへと移動する前に追加
        PlayerInventory.Instance.HandCards.Clear();
        PlayerInventory.Instance.DiscardCards.Clear();
        PlayerInventory.Instance.DeckCards.Clear();
        TorchManager.Ins.StopAllCoroutines(); // ← 追加
        await MapController.Ins.ReturnToMapAsync();
    }

    /// <summary>
    /// プレイヤーがカードを使用する。
    /// ボタンアタッチ用に定義
    /// </summary>
    /// <param name="handIndex">使用するカードの手札インデックス</param>
    public void PlayerUseCard(int handIndex)
    {
        if (_isBattleFinished) return;
        if (_enemies.Count == 0) return;

        var card = PlayerInventory.Instance.HandCards[handIndex];
        if (card == null) return; // nullスロットは無視

        var target = _enemies[CurrentTargetIndex];

        if (target.IsCounterWindow && TypeChart.IsEffective(card.CardType, target.EnemyType))
        {
            target.CancelAttack();
            Debugger.Log($"<color=cyan>カウンター成功！{card.DisplayName} で {target.Name} の攻撃をキャンセル！</color>");
        }

        Player.UseCard(_isPaused, handIndex, target);

        if (target.Instance != null)
        {
            EffectManager.Ins.PlayEffect(card.CardType, card.CardId, target.Instance.transform.position);
        }
    }

    void CreateEnemyFromSO(BattleSO battleSO)
    {
        var spawnPositions = GetSpawnPositions(battleSO.EnemyStatsList.Count);

        for (int i = 0; i < battleSO.EnemyStatsList.Count; i++)
        {
            var enemyStats = battleSO.EnemyStatsList[i];
            var enemy = new Enemy(
                enemyStats.EnemyName, CharacterType.Enemy,
                enemyStats.EnemyMaxHp, enemyStats.EnemyAttack,
                enemyStats.EnemyAttackInterval,
                enemyStats.EnemyType, enemyStats.EnemyExp, enemyStats.EnemyPrefab
            );
            enemy.IsBoss = enemyStats.IsBoss; // ← 追加

            _enemies.Add(enemy);

            // Prefabを生成して位置を設定
            if (enemy.EnemyPrefab != null)
            {
                var obj = Instantiate(enemy.EnemyPrefab, spawnPositions[i], Quaternion.identity);

                enemy.SetInstance(obj);

                var gauge = obj.GetComponent<EnemyView>();

                if (gauge != null) 
                {
                    enemy.SetGauge(gauge, enemy.MaxHp);
                }


                // アニメーションのオフセット
                var animator = obj.GetComponent<Animator>();
                if (animator != null)
                    animator.Play(0, 0, 0.33f * i);
            }
        }
    }

    private Vector3 GetSpawnPosition(float percentX)
    {
        var bounds = _spawnArea.bounds;
        float x = Mathf.Lerp(bounds.min.x, bounds.max.x, percentX);
        float y = bounds.center.y;
        return new Vector3(x, y, 0f);
    }

    private Vector3[] GetSpawnPositions(int enemyCount)
    {
        float[] percents = enemyCount switch
        {
            1 => new[] { 0.50f },
            2 => new[] { 0.30f, 0.60f },
            3 => new[] { 0.25f, 0.50f, 0.75f },
            _ => new[] { 0.50f }
        };

        var positions = new Vector3[percents.Length];
        for (int i = 0; i < percents.Length; i++)
            positions[i] = GetSpawnPosition(percents[i]);
        return positions;
    }

    void UpdateEnemyArrows()
    {
        for (int i = 0; i < _enemies.Count; i++)
        {
            var arrow = _enemies[i].Instance?.GetComponentInChildren<EnemyArrow>(true); // ← true追加
            if (arrow == null) continue;

            if (i == CurrentTargetIndex)
                arrow.Show();
            else
                arrow.Hide();
        }
    }
}
