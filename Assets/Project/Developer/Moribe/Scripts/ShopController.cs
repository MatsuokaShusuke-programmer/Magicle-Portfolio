using UnityEngine;
using System.Collections.Generic;

//テスト
using TMPro;

public class ShopController : SceneSingleton<ShopController>
{
    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }
    
    private MapShopData _shopData;
    private List<CardData> _shopCardDatas;
    private List<CardData> _myCardDatas;
    private bool _isMyInventoryOpen;
    private bool _isSelectOpenInventory;
    private int _selectIndex;

    void Initialize()
    {
        //var (eventData, shopData, battleData) = MapController.Ins.GetNodeData();
        //_shopData = shopData;
        //_shopCardDatas = _shopData._cards;
        //_myCardDatas = PlayerInventory.Instance.OwnedCards;
        //_isMyInventoryOpen = false;
        //_isSelectOpenInventory = false;
        //_selectIndex = 0;


        UpdateSelectedCardName();
        myInventoryCanvas.enabled = false;
        shopCanvas.enabled = true;
    }

    /// <summary>
    /// 所持カード一覧を表示する
    /// </summary>
    void OpenMyInventory()
    {
        _selectIndex = 0;
        _isMyInventoryOpen = true;
        _isSelectOpenInventory = false;
        UpdateSelectedCardName();

        Debug.Log("OpenMyInventory");
        myInventoryCanvas.enabled = true;
        shopCanvas.enabled = false;
    }

    void CloseMyInventory()
    {
        _isMyInventoryOpen = false;
        _isSelectOpenInventory = false;
        UpdateSelectedCardName();

        Debug.Log("CloseMyInventory");
        myInventoryCanvas.enabled = false;
        shopCanvas.enabled = true;
    }

    /// <summary>
    /// 所持カードを売却する
    /// </summary>
    /// <param name="cardData">売却するカードデータ</param>
    void SellMyCard(int cardIndex)
    {
        PlayerInventory.Instance.RemoveCardData(cardIndex);

        Debug.Log("SellMyCard: " + cardIndex);
    }

    /// <summary>
    /// ショップを閉じる
    /// </summary>
    void CloseShop()
    {
        // SceneController.Instance.SceneChange(SceneType.GameMap);
    }

    /// <summary>
    /// カードを購入する
    /// </summary>
    /// <param name="cardData">購入するカードデータ</param>
    void BuyCard(int cardIndex)
    {
        CardData cardData = _shopCardDatas[cardIndex];
        PlayerInventory.Instance.AddCardData(cardData);

        Debug.Log("BuyCard: " + cardData.name);
    }

    void Enter()
    {
        if(_isMyInventoryOpen)
        {
            SellMyCard(_selectIndex);
        }
        else//(!_isMyInventoryOpen)
        {
            if(_isSelectOpenInventory)
            {
                OpenMyInventory();
            }
            else
            {
                BuyCard(_selectIndex);
            }
        }
    }

    void Cancel()
    {
        if(_isMyInventoryOpen)
        {
            CloseMyInventory();
        }
        else//(!_isMyInventoryOpen)
        {
            CloseShop();
        }

    }

    //---インプットテスト---

    void Update()
    {
        InputRight();
        InputLeft();
        InputUp();
        InputDown();
        InputEnter();
        InputCancel();
    }

    public Canvas myInventoryCanvas;
    public Canvas shopCanvas;

    public TextMeshProUGUI selectedMyCardName;
    public TextMeshProUGUI selectedShopCardName;

    void UpdateSelectedCardName()
    {
        if(_isMyInventoryOpen)
        {
            selectedMyCardName.text = _myCardDatas[_selectIndex].name;
        }
        else
        {
            selectedShopCardName.text = _shopCardDatas[_selectIndex].name;
        }
    }

    void InputRight()
    {
        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            if(!_isMyInventoryOpen)
            {
            _selectIndex = (_selectIndex + 1) % _shopCardDatas.Count;
            }
            else
            {
                _selectIndex = (_selectIndex + 1) % _myCardDatas.Count;
            }
            UpdateSelectedCardName();
        }
    }

    void InputLeft()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if(!_isMyInventoryOpen)
            {
                _selectIndex = (_selectIndex - 1 + _shopCardDatas.Count) % _shopCardDatas.Count;
            }
            else
            {
                _selectIndex = (_selectIndex - 1 + _myCardDatas.Count) % _myCardDatas.Count;
            }
            UpdateSelectedCardName();
        }
    }

    void InputUp()
    {
        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            if(!_isMyInventoryOpen)
            {
                _isSelectOpenInventory = false;
                UpdateSelectedCardName();
            }
        }
    }

    void InputDown()
    {
        if(Input.GetKeyDown(KeyCode.DownArrow))
        {
            if(!_isMyInventoryOpen)
            {
                _isSelectOpenInventory = true;
                selectedShopCardName.text = "Open Inventory";
            }
        }
    }

    void InputEnter()
    {
        if(Input.GetKeyDown(KeyCode.J))
        {
            Enter();
        }
    }

    void InputCancel()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            Cancel();
        }
    }
}


