using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

public class PlayerInventory : MonoBehaviour
{
    const bool DEBUG_LOG = true;
    public static PlayerInventory Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    public CardDataBase CardDatabase;
    [SerializeField] private List<int> _initialCardIds = new List<int>();

    public List<CardData> OwnedCards = new List<CardData>();
    public List<CardData> DeckCards = new List<CardData>();
    public List<CardData> HandCards = new List<CardData>();
    public List<CardData> DiscardCards = new List<CardData>();

    [SerializeField] private int _coins = 0;
    public int Coins => _coins;

    public bool PickRandomCard(out CardData pickedCard)
    {
        pickedCard = null;
        if (OwnedCards.Count <= 0) return false;
        int randomIndex = Random.Range(0, OwnedCards.Count);
        pickedCard = OwnedCards[randomIndex];
        return true;
    }

    public bool TryLoseRandomCard(out CardData lostCard)
    {
        lostCard = null;
        if (OwnedCards.Count <= 0) return false;
        int randomIndex = Random.Range(0, OwnedCards.Count);
        lostCard = OwnedCards[randomIndex];
        RemoveCardData(randomIndex);
        return true;
    }

    public bool SpendCoins(int amount)
    {
        if (_coins < amount) return false;
        _coins -= amount;
        return true;
    }

    public void AddCoins(int amount) => _coins += amount;

    void Start()
    {

    }

    public void CreatePossessedCards()
    {
        OwnedCards.Clear();
        foreach (var cardId in _initialCardIds)
            OwnedCards.Add(CardDatabase.GetById(cardId));
    }

    public void InitializeDeck()
    {
        DeckCards.Clear();
        DeckCards.AddRange(OwnedCards);
        ShuffleDeck();
    }

    void ShuffleDeck()
    {
        DeckCards = DeckCards.OrderBy(_ => Random.value).ToList();
    }

    public void DrawFromDeck(int count)
    {
        // 初回のみ：スロットが空ならAddで4枠作る
        if (HandCards.Count < 4)
        {
            while (HandCards.Count < 4) HandCards.Add(null);
        }

        for (int i = 0; i < HandCards.Count && count > 0; i++)
        {
            if (HandCards[i] != null) continue; // 埋まってるスロットはスキップ
            if (DeckCards.Count == 0) break;
            HandCards[i] = DeckCards[0];
            DeckCards.RemoveAt(0);
            count--;
        }
    }

    /// <summary>
    /// カード使用後の補充処理。
    /// デッキに残りがあれば同じスロットに1枚補充。
    /// 手札が0になったらリフィル演出開始。
    /// </summary>
    public void ReplaceFromDeck(int index)
    {
        DiscardCards.Add(HandCards[index]);

        if (DeckCards.Count > 0)
        {
            HandCards[index] = DeckCards[0];
            DeckCards.RemoveAt(0);
            TorchManager.Ins.PlayCardUseAnimation(index);
            TorchManager.Ins.RefreshCardPanel(index);

            PlayerView.Ins?.UpdateDeckCount(DeckCards.Count);
        }
        else
        {
            // RemoveAt をやめて null で上書き（スロット保持）
            HandCards[index] = null;
            TorchManager.Ins.PlayCardUseAnimation(index);

            // 全スロットがnullになったらリフィル
            if (HandCards.TrueForAll(c => c == null))
            {
                TorchManager.Ins.StartRefillSequence(2f);
            }

            PlayerView.Ins?.UpdateDeckCount(DeckCards.Count);
        }
    }

    /// <summary>
    /// リフィル完了後にTorchManagerから呼ばれる
    /// </summary>
    public void OnRefillComplete()
    {
        RefillDeck();
        // HandCardsは4スロット固定のまま上書き
        DrawFromDeck(4);
        TorchManager.Ins.RebuildAllPanels();

        // BattleManager.PlayerUseCard() の最後に追加
        MagicEvaluator.Ins.Initialize();
    }

    public void CreateAllCardsForTitle()
    {
        OwnedCards.Clear();
        foreach (var card in CardDatabase.AllCards)
            OwnedCards.Add(card);
    }

    void RefillDeck()
    {
        DeckCards.Clear();
        DeckCards.AddRange(DiscardCards);
        DiscardCards.Clear();
        ShuffleDeck();
        Debug.Log($"<color=yellow>Refill: {DeckCards.Count} cards</color>");
    }

    public CardData GetCardData(int cardIndex) => HandCards[cardIndex];

    public void AddCardData(CardData cardData) => OwnedCards.Add(cardData);

    public void RemoveCardData(int cardIndex) => OwnedCards.RemoveAt(cardIndex);
}