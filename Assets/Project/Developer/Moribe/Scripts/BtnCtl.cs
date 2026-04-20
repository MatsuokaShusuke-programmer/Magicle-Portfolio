using UnityEngine;

public class BtnCtl : MonoBehaviour
{
    MapController _mapController;
    SceneController _sceneController;
    void Start()
    {
        _mapController = MapController.Ins;
        _sceneController = SceneController.Instance;
    }

    public void SelNextBtn(int index)
    {
        // _mapController.SelectNextMap(index);
    }
    public void SelLoadBtn(int index)
    {
        _sceneController.TestButton(index);
    }

    public void BuyCardBtn(int cardIndex)
    {
        //var (eventData, shopData, battleData) = _mapController.GetNodeData();
        //CardData cardData = shopData.GiveCardData(cardIndex);
        //PlayerInventory.Instance.AddCardData(cardData);
    }
}
