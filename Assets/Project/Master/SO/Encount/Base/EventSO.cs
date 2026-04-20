using UnityEngine;

[CreateAssetMenu(fileName = "New EventSO", menuName = "Map/EventSO")]
public class EventSO : ScriptableObject
{
    [Header("メッセージ(4つ)")]
    [TextArea] public string Message1;
    [TextArea] public string Message2;
    [TextArea] public string Message3;
    [TextArea] public string Message4;

    [Header("報酬カード(2つもらう用)")]
    public CardData[] RewardCards;

    [Header("経験値報酬")]
    public int RewardExp = 100;
}