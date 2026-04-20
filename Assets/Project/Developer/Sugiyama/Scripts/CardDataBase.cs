using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardDataBase", menuName = "Card/CardDataBase")]
public class CardDataBase : ScriptableObject
{
    [SerializeField] private List<CardData> _cards = new List<CardData>();

    public IReadOnlyList<CardData> AllCards => _cards;

    public CardData GetById(int id)
    {
        var card = _cards.Find(c => c.CardId == id);
        if (card == null)
        {
            Debug.LogError($"CardData not found: id = {id}");
            return null;
        }
        return card;
    }
}