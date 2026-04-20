using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageEffect : SceneSingleton<DamageEffect>
{
    [SerializeField] private Image _overlayImage;
    [SerializeField] private float _flashDuration = 0.3f;

    private Coroutine _flashCoroutine;

    public void PlayEffect(CardType enemyType)
    {
        Color color = enemyType switch
        {
            CardType.Fire => new Color(1f, 0f, 0f, 0.4f), // Ô
            CardType.Water => new Color(0f, 0f, 1f, 0.4f), // Â
            CardType.Wind => new Color(0f, 1f, 0f, 0.4f), // —Î
            CardType.Normal => new Color(1f, 1f, 1f, 0.4f), // ”’
            _ => new Color(1f, 1f, 1f, 0.4f)
        };

        if (_flashCoroutine != null)
            StopCoroutine(_flashCoroutine);
        _flashCoroutine = StartCoroutine(FlashCoroutine(color));
    }

    private IEnumerator FlashCoroutine(Color color)
    {
        _overlayImage.color = color;

        float elapsed = 0f;
        while (elapsed < _flashDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(color.a, 0f, elapsed / _flashDuration);
            _overlayImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        _overlayImage.color = new Color(0f, 0f, 0f, 0f);
    }
}