using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneChangeEffect : MonoBehaviour
{
    [SerializeField] Image sceneOverlay = null;

    Color clearColor = Color.clear;
    Color blackColor = Color.black;

    void Start()
    {
        sceneOverlay.color = Color.clear;
    }

    public void OverlayFade(float _fadeTime, bool _isIn)
    {
        if (_isIn)
        {
            StartCoroutine(OverlayColorChange(_fadeTime, clearColor, blackColor));
        }
        else
        {
            StartCoroutine(OverlayColorChange(_fadeTime, blackColor, clearColor));
        }
    }

    IEnumerator OverlayColorChange(float _fadeTime, Color _fromColor, Color _toColor)
    {
        float elapsedTime = 0;
        while (elapsedTime < _fadeTime)
        {
            elapsedTime += Time.deltaTime;
            sceneOverlay.color = Color.Lerp(_fromColor, _toColor, elapsedTime / _fadeTime);
            yield return null;
        }
    }
}
