using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EnemyView : MonoBehaviour
{
    [SerializeField] private Slider _hpSlider;
    [SerializeField] private TMP_Text _attackTimerText;

    [Header("カウンターウィンドウ")]
    [SerializeField] private float _blinkInterval = 0.1f;
    [SerializeField] private Color _blinkColor = Color.red;

    private Color _defaultColor;
    private Coroutine _blinkCoroutine;

    void Awake()
    {
        _defaultColor = _attackTimerText.color;
    }

    public void InitHp(int maxHp)
    {
        _hpSlider.maxValue = maxHp;
        _hpSlider.value = maxHp;
    }

    public void UpdateHp(int currentHp)
    {
        _hpSlider.value = currentHp;
    }

    public void UpDateCountdown(float timer, float interval)
    {
        float remaining = interval - timer;
        _attackTimerText.text = Mathf.Ceil(remaining).ToString();
    }

    public void ShowCounterWindow(bool isActive)
    {
        if (isActive)
        {
            if (_blinkCoroutine != null) StopCoroutine(_blinkCoroutine);
            _blinkCoroutine = StartCoroutine(BlinkText());
        }
        else
        {
            if (_blinkCoroutine != null)
            {
                StopCoroutine(_blinkCoroutine);
                _blinkCoroutine = null;
            }
            _attackTimerText.color = _defaultColor; // 元の色に戻す
        }
    }

    IEnumerator BlinkText()
    {
        while (true)
        {
            _attackTimerText.color = _blinkColor;
            yield return new WaitForSeconds(_blinkInterval);
            _attackTimerText.color = _defaultColor;
            yield return new WaitForSeconds(_blinkInterval);
        }
    }
}