using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerView : PersistentSingleton<PlayerView>
{
    [SerializeField] private Slider _hpSlider;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _deckText;
    [SerializeField] private Image _reloadCircle;

    [Header("•\Ž¦‚·‚éƒV[ƒ“–¼")]
    [SerializeField] private string[] _showScenes = { "Main_Battle", "Main_Map", "Main_Event" };

    protected override void Awake()
    {
        base.Awake();
        if (Ins != this) return;
        SceneManager.sceneLoaded += OnSceneLoded;
        UpdateVisibility(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoded(Scene scene, LoadSceneMode mode)
    {
        UpdateVisibility(scene.name);
        if (gameObject.activeSelf && PlayerManager.Ins?.Player != null)
        {
            var player = PlayerManager.Ins.Player;
            UpdateHp(player.CurrentHp);
            UpdateLevel(player.Level);
            UpdateDeckCount(PlayerInventory.Instance.OwnedCards.Count);
        }
    }

    void UpdateVisibility(string sceneName)
    {
        bool shouldShow = System.Array.Exists(_showScenes, s => s == sceneName);
        gameObject.SetActive(shouldShow);
    }

    public void InitHp(int maxHp)
    {
        _hpSlider.maxValue = maxHp;
        _hpSlider.value = maxHp;
    }

    public void UpdateHp(int currentHp)
    {
        _hpSlider.value = currentHp;
    }

    public void UpdateLevel(int level)
    {
        _levelText.text = $"Lv.{level}";
    }

    public void UpdateDeckCount(int count)
    {
        _deckText.text = $"{count}";
    }

    public void PlayReloadAnimation(float duration)
    {
        _reloadCircle.fillAmount = 0f;
        _reloadCircle.gameObject.SetActive(true);
        _reloadCircle.DOFillAmount(1f, duration).OnComplete(() =>
        {
            _reloadCircle.gameObject.SetActive(false);
        });
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoded;
    }
}