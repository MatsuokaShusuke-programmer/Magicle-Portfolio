using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TitleManager : SceneSingleton<TitleManager>
{
    [Header("タイトルロゴ画像")]
    [SerializeField] private GameObject _logo1; // 通常
    [SerializeField] private GameObject _logo2; // HP50%以下
    [SerializeField] private GameObject _logo3; // HP10%以下

    [Header("シェイク設定")]
    [SerializeField] private RectTransform _logoRoot; // 3枚の親オブジェクト
    [SerializeField] private float _shakeDuration = 0.3f;
    [SerializeField] private float _shakeStrength = 20f;

    void Start()
    {
        PlayerInventory.Instance.CreateAllCardsForTitle(); // ← 追加

        // 初期状態
        _logo1.SetActive(true);
        _logo2.SetActive(false);
        _logo3.SetActive(false);

        StartCoroutine(RegisterAfterInit());
    }

    System.Collections.IEnumerator RegisterAfterInit()
    {
        yield return null;
        if (BattleManager.Ins.Enemies.Count == 0)
        {
            Debug.LogError("TitleWallが見つかりません。BattleSOの設定を確認してください。");
            yield break;
        }
        var titleWall = BattleManager.Ins.Enemies[0];

        titleWall.OnDamaged += OnTitleWallDamaged;
    }

    void OnTitleWallDamaged(int currentHp, int maxHp)
    {
        // カメラシェイクの代わりにロゴをシェイク
        _logoRoot.DOShakeAnchorPos(_shakeDuration, _shakeStrength);

        float ratio = (float)currentHp / maxHp;
        if (ratio <= 0f)
        {
            PlayerInventory.Instance.CreatePossessedCards(); // ← 追加
            PlayerInventory.Instance.DiscardCards.Clear(); // ← 追加
            _ = SceneLoadingSystem.Instance.LoadSceneAsync(SceneIndex.Map);
        }
        else if (ratio < 0.5f)
        {
            _logo1.SetActive(false);
            _logo2.SetActive(false);
            _logo3.SetActive(true);
        }
        else if (ratio < 0.75f)
        {
            _logo1.SetActive(false);
            _logo2.SetActive(true);
            _logo3.SetActive(false);
        }
    }
}