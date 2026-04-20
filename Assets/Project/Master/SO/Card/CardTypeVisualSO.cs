using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardTypeVisualSO", menuName = "Card/CardTypeVisualSO")]
public class CardTypeVisualSO : ScriptableObject
{
    [Header("土台スプライト")]
    public Sprite FireBase;
    public Sprite WaterBase;
    public Sprite WindBase;
    public Sprite NormalBase;
    public Sprite HealBase;

    [Header("矢印スプライト（CardIdで管理）")]
    public ArrowEntry[] ArrowSprites;

    [Header("土台の調整")]
    public Vector2 BaseSize = new Vector2(200, 200);
    public Vector2 BaseOffset = Vector2.zero;

    [Header("矢印の調整")]
    public Vector2 ArrowSize = new Vector2(200, 200);
    public Vector2 ArrowOffset = Vector2.zero;

    [Header("たいまつの調整")]
    public Vector2 TorchSize = new Vector2(100, 100);  // 画像の縦横サイズ
    public float TorchRadius = 200f;                   // 円の半径
    public Vector2 TorchOffset = Vector2.zero;         // 円の中心オフセット

    [Serializable]
    public class ArrowEntry
    {
        public int CardId;
        public Sprite ArrowSprite;
    }

    public Sprite GetBaseSprite(CardType cardType, bool isHeal)
    {
        if (isHeal) return HealBase;
        return cardType switch
        {
            CardType.Fire => FireBase,
            CardType.Water => WaterBase,
            CardType.Wind => WindBase,
            CardType.Normal => NormalBase,
            _ => NormalBase
        };
    }

    public Sprite GetArrowSpriteById(int cardId)
    {
        foreach (var entry in ArrowSprites)
        {
            if (entry.CardId == cardId) return entry.ArrowSprite;
        }
        return null;
    }
}