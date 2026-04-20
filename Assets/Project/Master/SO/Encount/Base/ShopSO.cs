// ShopSO.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New ShopSO", menuName = "Map/ShopSO")]
public class ShopSO : ScriptableObject
{
    [Header("”Ì”„‚·‚é–‚–@")]
    public List<CardData> Cards = new List<CardData>();

    [Header("”„‹p§ŒÀ")]
    public int SellLimit = 3; // 1‰ñ‚Ì–K–â‚Å”„‚ê‚é–‡”
}