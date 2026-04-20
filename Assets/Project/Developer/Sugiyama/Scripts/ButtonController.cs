using UnityEngine;
using UnityEngine.UI;

// バトル・イベント・ショップシーン側に置くスクリプト
public class ButtonController : MonoBehaviour
{
    [SerializeField] private Button _returnButton;

    void Start()
    {
        _returnButton.onClick.AddListener(async () =>
            await MapController.Ins.ReturnToMapAsync()
        );
    }
}
