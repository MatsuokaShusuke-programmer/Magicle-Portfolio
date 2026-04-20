using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinView : PersistentSingleton<CoinView>
{
    [SerializeField] private TMP_Text _coinText;

    [Header("ショップ限定")]
    [SerializeField] private TMP_Text _sellLimitText; // ショップ限定

    [Header("表示するシーン名")]
    [SerializeField] private string[] _showScenes = { "Map", "Main_Shop" };

    protected override void Awake()
    {
        base.Awake();
        if (Ins != this) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateVisibility(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateVisibility(scene.name);
        if (gameObject.activeSelf)
        {
            UpdateCoin(PlayerInventory.Instance.Coins);
        }

        // ショップ限定：売却制限テキストの表示切り替え
        if (_sellLimitText != null)
            _sellLimitText.gameObject.SetActive(scene.name == "Main_Shop");
    }

    void UpdateVisibility(string sceneName)
    {
        bool shouldShow = System.Array.Exists(_showScenes, s => s == sceneName);
        gameObject.SetActive(shouldShow);
    }

    public void UpdateCoin(int amount)
    {
        _coinText.text = $"{amount}G";
    }

    public void UpdateSellLimit(int current, int max)
    {
        if (_sellLimitText == null) return;
        _sellLimitText.text = $"売却 {current} / {max}";
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}