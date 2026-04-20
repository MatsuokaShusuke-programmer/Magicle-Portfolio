using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// カードの見た目（土台・矢印・たいまつ）を生成する共通クラス
/// TorchManagerとCardButtonViewから使い回す
/// </summary>
public static class CardVisualBuilder
{
    /// <summary>
    /// 指定パネルに土台・矢印・たいまつを生成する
    /// </summary>
    public static void Build(
        RectTransform panel,
        CardData cardData,
        CardTypeVisualSO visual,
        Sprite off,
        Sprite on,
        Sprite offStrong,
        Sprite onStrong,
        out Dictionary<Direction8Way, CardTorchInfo> torchMap)
    {
        torchMap = new Dictionary<Direction8Way, CardTorchInfo>();

        // ---土台を一番下に生成---
        var baseObj = new GameObject("CardBase");
        baseObj.transform.SetParent(panel, false);
        baseObj.transform.SetAsFirstSibling();
        var baseImage = baseObj.AddComponent<Image>();
        baseImage.sprite = visual.GetBaseSprite(cardData.CardType, cardData.IsHeal);
        baseImage.rectTransform.sizeDelta = visual.BaseSize;
        baseImage.rectTransform.anchoredPosition = visual.BaseOffset;

        // ---矢印を土台の上に生成（スプライトがあるときのみ）---
        Sprite arrowSprite = visual.GetArrowSpriteById(cardData.CardId);
        if (arrowSprite != null)
        {
            var arrowObj = new GameObject("CardArrow");
            arrowObj.transform.SetParent(panel, false);
            arrowObj.transform.SetSiblingIndex(1);
            var arrowImage = arrowObj.AddComponent<Image>();
            arrowImage.sprite = arrowSprite;
            arrowImage.rectTransform.sizeDelta = visual.ArrowSize;
            arrowImage.rectTransform.anchoredPosition = visual.ArrowOffset;
        }

        // ---たいまつ生成---
        float sin45 = 0.7071f;
        float r = visual.TorchRadius;
        float rs = r * sin45;
        Vector2 offset = visual.TorchOffset;

        var posMap = new Dictionary<Direction8Way, Vector2>
        {
            { Direction8Way.DownLeft,  offset + new Vector2(-rs, -rs) },
            { Direction8Way.Down,      offset + new Vector2(0,   -r)  },
            { Direction8Way.DownRight, offset + new Vector2(rs,  -rs) },
            { Direction8Way.Left,      offset + new Vector2(-r,  0)   },
            { Direction8Way.Neutral,   offset + new Vector2(0,   0)   },
            { Direction8Way.Right,     offset + new Vector2(r,   0)   },
            { Direction8Way.UpLeft,    offset + new Vector2(-rs, rs)  },
            { Direction8Way.Up,        offset + new Vector2(0,   r)   },
            { Direction8Way.UpRight,   offset + new Vector2(rs,  rs)  },
        };

        for (int i = 0; i < cardData.Spells.Length; i++)
        {
            var spell = cardData.Spells[i];
            if (!posMap.ContainsKey(spell.Direction)) continue;

            var obj = new GameObject($"Torch_{spell.Direction}");
            obj.transform.SetParent(panel, false);
            var image = obj.AddComponent<Image>();
            image.sprite = spell.IsStrong ? offStrong : off;
            image.rectTransform.localPosition = posMap[spell.Direction];
            image.rectTransform.sizeDelta = visual.TorchSize;

            torchMap[spell.Direction] = new CardTorchInfo
            {
                Image = image,
                IsStrong = spell.IsStrong,
                OffSprite = off,
                OnSprite = on,
                OffStrongSprite = offStrong,
                OnStrongSprite = onStrong,
            };
        }
    }
}

/// <summary>
/// たいまつの情報（点灯・消灯に使う）
/// </summary>
public struct CardTorchInfo
{
    public Image Image;
    public bool IsStrong;
    public Sprite OffSprite;
    public Sprite OnSprite;
    public Sprite OffStrongSprite;
    public Sprite OnStrongSprite;

    public void LightUp()
    {
        if (Image == null)
        {
            return;
        }
        Image.sprite = IsStrong ? OnStrongSprite : OnSprite;
    }

    public void LightOff()
    {
        if (Image == null) return;
        Image.sprite = IsStrong ? OffStrongSprite : OffSprite;
    }

    public void StartHint(Color hintColor, float duration)
    {
        if (Image == null) return;
        DOTween.Kill(Image); // 既存のTweenを止める
        Image.DOColor(hintColor, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetTarget(Image); // ← ImageオブジェクトをIDに使う
    }

    public void StopHint()
    {
        if (Image == null) return;
        DOTween.Kill(Image); // このImageだけKill
        Image.color = Color.white;
    }
}