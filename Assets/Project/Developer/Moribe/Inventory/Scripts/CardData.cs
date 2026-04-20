using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Card", menuName = "Card/Base Card")]
public class CardData : ScriptableObject
{
    public int CardId;
    public string DisplayName;
    public int Damage;
    public int Cost;
    public CardType CardType;
    public Spell[] Spells = new Spell[] { new Spell(true,Direction8Way.Neutral,false) };
    [TextArea] public string Description;

    public bool IsHeal;
}

public enum CardType
{
    Fire = 0,
    Water,
    Wind,
    Normal,
}
