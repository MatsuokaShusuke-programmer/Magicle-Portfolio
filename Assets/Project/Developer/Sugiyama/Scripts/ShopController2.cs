using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class ShopController2 : SceneSingleton<ShopController2>
{
    private ShopSO _shopData;
    private List<CardData> _shopCardDatas;
    private List<CardData> _myCardDatas;
    private int _soldCount;

    [SerializeField] private CardButtonView _cardButtonPrefab;
    [SerializeField] private Transform _shopCardParent;
    [SerializeField] private Transform _myCardParent;

    // 生成したCardButtonViewを管理
    private List<CardButtonView> _cardButtonViews = new List<CardButtonView>();

    [SerializeField] private ScrollRect _shopScrollRect;
    [SerializeField] private ScrollRect _myScrollRect;

    private bool _isInitialized = false;

    private HashSet<CardData> _soldThisSession = new HashSet<CardData>();

    private HashSet<CardData> _boughtThisSession = new HashSet<CardData>();

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    void Initialize()
    {
        _shopData = MapController.Ins.CurrentNode.ShopData;

        if (_shopData == null)
        {
            Debug.Log("ShopDataがnullです。");
            return;
        }

        _shopCardDatas = new List<CardData>(_shopData.Cards);
        _myCardDatas = PlayerInventory.Instance.OwnedCards;
        _soldCount = 0;

        SpawnShopCards();
        SpawnMyCards();

        // 初期化完了後にスクロール位置を左端にリセット
        _isInitialized = true;
        // 1フレーム待ってからスクロール位置をリセット
        StartCoroutine(ResetScrollPosition());

        CoinView.Ins?.UpdateSellLimit(0, _shopData.SellLimit); // ← 追加
    }

    System.Collections.IEnumerator ResetScrollPosition()
    {
        yield return null; // 1フレーム待つ
        _shopScrollRect.horizontalNormalizedPosition = 0f;
        _myScrollRect.horizontalNormalizedPosition = 0f;
    }

    void SpawnShopCards()
    {
        // イベント登録（重複登録を防ぐため先に解除）
        UINavigator.Ins.OnIndexChanged -= OnSelectionChanged;
        UINavigator.Ins.OnIndexChanged += OnSelectionChanged;

        for (int i = 0; i < _shopCardDatas.Count; i++)
        {
            int index = i;
            var btn = Instantiate(_cardButtonPrefab, _shopCardParent);
            btn.Setup(_shopCardDatas[i], () => BuyCard(index));
            _cardButtonViews.Add(btn);
            UINavigator.Ins.AddButton(btn.GetComponent<Button>());
        }

        // 最初の1枚を選択状態にする
        if (_cardButtonViews.Count > 0)
            _cardButtonViews[0].SetSelected(true);
    }

    void SpawnMyCards()
    {
        for (int i = 0; i < _myCardDatas.Count; i++)
        {
            int index = i;
            var btn = Instantiate(_cardButtonPrefab, _myCardParent);
            btn.Setup(_myCardDatas[i], () => SellMyCard(index));
            _cardButtonViews.Add(btn);
            UINavigator.Ins.AddButton(btn.GetComponent<Button>());
        }
    }

    void BuyCard(int cardIndex)
    {
        CardData cardData = _shopCardDatas[cardIndex];
        if (!PlayerInventory.Instance.SpendCoins(cardData.Cost))
        {
            Debug.Log("コインが足りません。");
            return;
        }

        SoundManager.Ins.PlayOneShotSE(0);

        // 今セッションで売ったカードなら売却カウントを戻す
        if (_soldThisSession.Contains(cardData))
        {
            _soldCount--;
            _soldThisSession.Remove(cardData);
        }

        _shopCardDatas.RemoveAt(cardIndex);
        PlayerInventory.Instance.AddCardData(cardData);
        _boughtThisSession.Add(cardData); // 追加
        CoinView.Ins?.UpdateCoin(PlayerInventory.Instance.Coins); // ← 追加
        CoinView.Ins?.UpdateSellLimit(_soldCount, _shopData.SellLimit); // ← 追加
        RefreshShop();
    }

    void SellMyCard(int cardIndex)
    {
        CardData cardData = _myCardDatas[cardIndex];

        // 今セッションで買ったカードなら売却カウントを消費しない
        bool isBoughtThisSession = _boughtThisSession.Contains(cardData);

        if (!isBoughtThisSession && _soldCount >= _shopData.SellLimit)
        {
            Debug.Log("売却上限に達しました。");
            return;
        }
        SoundManager.Ins.PlayOneShotSE(0);

        PlayerInventory.Instance.RemoveCardData(cardIndex);
        _shopCardDatas.Add(cardData);
        PlayerInventory.Instance.AddCoins(cardData.Cost);

        if (!isBoughtThisSession)
            _soldCount++;
        else
            _boughtThisSession.Remove(cardData); // 買い戻しリストから削除

        _soldThisSession.Add(cardData);
        CoinView.Ins?.UpdateCoin(PlayerInventory.Instance.Coins); // ← 追加
        CoinView.Ins?.UpdateSellLimit(_soldCount, _shopData.SellLimit); // ← 追加
        RefreshShop();
    }

    /// <summary>
    /// ショップ全体をリフレッシュ
    /// </summary>
    void RefreshShop()
    {
        UINavigator.Ins.OnIndexChanged -= OnSelectionChanged;
        UINavigator.Ins.ClearButtons();
        _cardButtonViews.Clear();
        SpawnShopCards();
        SpawnMyCards();
    }

    void OnSelectionChanged(int prevIndex, int currentIndex)
    {
        if (prevIndex >= 0 && prevIndex < _cardButtonViews.Count)
            _cardButtonViews[prevIndex].SetSelected(false);

        if (currentIndex >= 0 && currentIndex < _cardButtonViews.Count)
            _cardButtonViews[currentIndex].SetSelected(true);

        // スクロール追従
        ScrollToIndex(currentIndex);
    }

    void ScrollToIndex(int index)
    {
        if (!_isInitialized) return;

        int shopCount = _shopCardDatas.Count;
        int myCount = _myCardDatas.Count;

        if (index < shopCount)
        {
            float t = shopCount <= 1 ? 0 : (float)index / (shopCount - 1);
            _shopScrollRect.horizontalNormalizedPosition = t;
        }
        else
        {
            int localIndex = index - shopCount;
            float t = myCount <= 1 ? 0 : (float)localIndex / (myCount - 1);
            _myScrollRect.horizontalNormalizedPosition = t;
        }
    }

    public void CloseShop()
    {
        UINavigator.Ins.OnIndexChanged -= OnSelectionChanged;
        _ = MapController.Ins.ReturnToMapAsync();
    }

    void Update()
    {
        if (InputManager.Ins.IsEastButtonDown)
            CloseShop();
    }
}