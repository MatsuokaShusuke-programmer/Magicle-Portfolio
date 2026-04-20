using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lスティックの入力によってPlayerのスプライトと変える
/// </summary>
public class PlayerVisualManager:SceneSingleton<PlayerVisualManager>
{
    Image _image;

    [Tooltip("0から左下、下、右下、左、ニュートラル、右、左上、上、右上")]
    [SerializeField]
    Sprite[] _sprites = new Sprite[9];

    //---インスタンス---
    InputManager _inputManager;

    void Start()
    {
        _inputManager=InputManager.Ins;

        _image=GetComponent<Image>();
    }


    void Update()
    {
        UpdateSprite();
    }

    /// <summary>
    /// Lスティックの入力によってSpriteの更新
    /// </summary>
    public void UpdateSprite()
    {
        //Lスティックの現在の入力を取得
        Direction8Way currentDirection
            = _inputManager.CurrentLeftStickDirection8Way;

        //Lスティックの現在の入力と直前の入力が同じときリターン
        if(currentDirection==_inputManager.PreviousLeftStickDirection8Way)
            return;

        _image.sprite=_sprites[(int)currentDirection-1];
    }
}