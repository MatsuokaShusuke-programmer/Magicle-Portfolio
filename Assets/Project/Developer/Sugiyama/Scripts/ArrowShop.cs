using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ArrowShop : MonoBehaviour
{
    [SerializeField] float _floatHeight = 2f;
    [SerializeField] float _duration = 1f;

    void Start()
    {
        GetComponent<RectTransform>()
            .DOAnchorPosY(
                GetComponent<RectTransform>().anchoredPosition.y + _floatHeight,
                _duration
            )
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}