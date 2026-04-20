using UnityEngine;
using System.Threading.Tasks;
public class MapPlayerIcon : SceneSingleton<MapPlayerIcon>
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private float _moveSpeed = 300f;
    [SerializeField] private Vector2 _offset = new Vector2(0f, -50f);
    bool _isMoving = false;

    protected override void Awake()
    {
        base.Awake();
        var savedPosition = MapController.Ins.LastPlayerIconPosition;
        if (savedPosition != new Vector2(-9999, -9999))
        {
            _rectTransform.anchoredPosition = savedPosition;
        }
    }

    public async Task<Vector2> MoveToAsync(Vector2 targetPosition)
    {
        if (_isMoving) return _rectTransform.anchoredPosition;
        _isMoving = true;
        SceneLoadingSystem.Instance.SetLoading(true); // Å© í«â¡

        var destination = targetPosition + _offset;
        while (Vector2.Distance(_rectTransform.anchoredPosition, destination) > 2f)
        {
            _rectTransform.anchoredPosition = Vector2.MoveTowards(
                _rectTransform.anchoredPosition,
                destination,
                _moveSpeed * Time.deltaTime
            );
            await Task.Yield();
        }
        _rectTransform.anchoredPosition = destination;
        _isMoving = false;
        SceneLoadingSystem.Instance.SetLoading(false); // Å© í«â¡
        return destination;
    }
}