using UnityEngine;
using System.Collections.Generic;
/// <summary>
///Shopを管理するデータ
/// </summary>
[CreateAssetMenu(
    fileName = "ShopData",
    menuName = "ScriptableObjects/Map/ShopData"
)]
public class MapShopData : ScriptableObject
{
    [Tooltip("名前\n"+
        "プログラムでは使わない")]
    [SerializeField]
    string _name;

    //moribe:カードデータを保持させます
    [Header("商品")]
    public List<CardData> _cards = new List<CardData>();

    /// <summary>
    /// moribe:カードデータを渡す。
    /// </summary>
    /// <param name="cardIndex">カードのインデックス</param>
    /// <returns>カードデータ</returns>
    /// <returns></returns>
    public CardData GiveCardData(int cardIndex)
    {
        return _cards[cardIndex];
    }

    //moribe:重複してカードを取得できるから、フラグ管理をすること
    //syopManで管理させます

    //ショップのデータ
}
