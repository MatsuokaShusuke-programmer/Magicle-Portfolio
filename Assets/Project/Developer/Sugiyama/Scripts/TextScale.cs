using DG.Tweening;
using UnityEngine;
using TMPro;

public class TextScale : MonoBehaviour
{
    [SerializeField] float _scaleUp = 1.05f;
    [SerializeField] float _duration = 1f;

    void Start()
    {
        transform
            .DOScale(_scaleUp, _duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}