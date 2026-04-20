using UnityEngine;

public class MapCameraController : MonoBehaviour
{
    [Header("追従対象")]
    [SerializeField] Transform _target; // MapPlayerIconのTransform

    [Header("移動設定")]
    [SerializeField] float _followSpeed = 5f; // 追従速度

    [Header("移動範囲制限")]
    [SerializeField] Collider2D _boundsCollider; // 範囲を決めるCollider2D

    Camera _camera;
    float _halfHeight;
    float _halfWidth;

    void Start()
    {
        _camera = GetComponent<Camera>();

        // カメラの半分のサイズを計算
        _halfHeight = _camera.orthographicSize;
        _halfWidth = _halfHeight * _camera.aspect;

        // 初期位置をコマに即座に合わせる
        if (_target != null)
            transform.position = ClampPosition(_target.position);
    }

    void LateUpdate()
    {
        if (_target == null) return;

        // 目標位置を計算して範囲内にクランプ
        Vector3 targetPos = ClampPosition(_target.position);

        // スムーズに追従
        transform.position = Vector3.Lerp(transform.position, targetPos, _followSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Collider2DのBoundsの範囲内にカメラ位置をクランプする
    /// </summary>
    Vector3 ClampPosition(Vector3 targetPos)
    {
        float z = transform.position.z; // カメラのZ座標は固定

        if (_boundsCollider != null)
        {
            Bounds bounds = _boundsCollider.bounds;

            float clampedX = Mathf.Clamp(targetPos.x,
                bounds.min.x + _halfWidth,
                bounds.max.x - _halfWidth);

            float clampedY = Mathf.Clamp(targetPos.y,
                bounds.min.y + _halfHeight,
                bounds.max.y - _halfHeight);

            return new Vector3(clampedX, clampedY, z);
        }

        return new Vector3(targetPos.x, targetPos.y, z);
    }
}