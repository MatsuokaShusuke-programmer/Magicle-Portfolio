using DG.Tweening;
using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    [SerializeField] float _floatHeight = 2f;
    [SerializeField] float _duration = 1f;

    RectTransform _rect;
    Vector2 _startPos;

    void Awake() // Å© StartÇ©ÇÁAwakeÇ…ïœçX
    {
        _rect = GetComponent<RectTransform>();
        _startPos = _rect.anchoredPosition;

        _rect.DOAnchorPosY(_startPos.y + _floatHeight, _duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetAutoKill(false)
            .Pause();

        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _rect.anchoredPosition = _startPos;
        DOTween.Play(_rect);
    }

    public void Hide()
    {
        DOTween.Pause(_rect);
        gameObject.SetActive(false);
    }
}