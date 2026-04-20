using UnityEngine;

public class CameraShake : PersistentSingleton<CameraShake>
{
    public struct ShakeInfo
    {
        public ShakeInfo(float duration, float strength, float vibrato, Vector2 randomOffset)
        {
            Duration = duration;
            Strength = strength;
            Vibrato = vibrato;
            RandomOffset = randomOffset;
        }

        public float Duration { get; }
        public float Strength { get; }
        public float Vibrato { get; }
        public Vector2 RandomOffset { get; }
    }

    private ShakeInfo _shakeInfo;

    private Vector3 _initPosition;

    private bool _isDoShake;

    private float _totalShakeTime;

    private void Start()
    {
        _initPosition = gameObject.transform.position;
    }

    private void Update()
    {
        if (!_isDoShake)
        {
            return;
        }

        gameObject.transform.position = GetUpdateShakePosition(
            _shakeInfo,
            _totalShakeTime,
            _initPosition);

        _totalShakeTime += Time.deltaTime;

        if(_totalShakeTime >= _shakeInfo.Duration)
        {
            _isDoShake = false;
            _totalShakeTime = 0.0f;

            gameObject.transform.position = _initPosition;
        }
    }

    private Vector3 GetUpdateShakePosition(ShakeInfo shakeInfo, float totalTime, Vector3 initPosition)
    {
        var strength = shakeInfo.Strength;
        var randomOffset = shakeInfo.RandomOffset;
        var randomX = GetPerlinNoiseValue(randomOffset.x, strength, totalTime);
        var randomY = GetPerlinNoiseValue(randomOffset.y, strength, totalTime);

        randomX *= strength;
        randomY *= strength;

        var vibrato = shakeInfo.Vibrato;

        var ratio = 1.0f - totalTime / shakeInfo.Duration;

        vibrato *= ratio;

        randomX = Mathf.Clamp(randomX, -vibrato, vibrato);
        randomY = Mathf.Clamp(randomY, -vibrato, vibrato);

        var position = initPosition;
        position.x += randomX;
        position.y += randomY;

        return position;
    }

    private float GetPerlinNoiseValue(float offset, float speed, float time)
    {
        var perlinNoise = Mathf.PerlinNoise(offset + speed * time, 0.0f);

        return (perlinNoise - 0.5f) * 2.0f;
    }

    public void StartShake(float duration, float strength, float vibrato)
    {
        var randomOffset = new Vector2(Random.Range(0.0f, 100.0f), Random.Range(0.0f, 100.0f));
        _shakeInfo = new ShakeInfo(duration, strength, vibrato, randomOffset);
        _isDoShake = true;
        _totalShakeTime = 0.0f;
    }
}
