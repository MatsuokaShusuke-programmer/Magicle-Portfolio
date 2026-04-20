using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ショップのカードボタン。土台・矢印・たいまつ＋値段・ダメージを表示する。
/// </summary>
public class CardButtonView : MonoBehaviour
{
    [Header("カードビジュアル生成先")]
    [SerializeField] RectTransform _cardVisualPanel;

    [Header("テキスト")]
    [SerializeField] TMP_Text _nameText;
    [SerializeField] TMP_Text _priceText;
    [SerializeField] TMP_Text _damageText;

    [Header("Sprites")]
    [SerializeField] Sprite _off;
    [SerializeField] Sprite _on;
    [SerializeField] Sprite _offStrong;
    [SerializeField] Sprite _onStrong;

    [Header("属性ビジュアル")]
    [SerializeField] CardTypeVisualSO _cardTypeVisual; // Inspectorでアサイン

    [Header("選択アイコン")]
    [SerializeField] GameObject _selectIcon;

    Button _button;

    void Awake()
    {
        _button = GetComponent<Button>();
        _selectIcon.SetActive(false); // 最初は非表示
    }

    /// <summary>
    /// カードの見た目とボタンのコールバックをセットアップ
    /// </summary>
    public void Setup(CardData cardData, System.Action onSelected)
    {
        _nameText.text = cardData.DisplayName;
        _priceText.text = $"{cardData.Cost}G";
        _damageText.text = $"ATK {cardData.Damage}";

        CardVisualBuilder.Build(
            _cardVisualPanel,
            cardData,
            _cardTypeVisual, // ←これに変更
            _off, _on, _offStrong, _onStrong,
            out _
        );

        _button.onClick.AddListener(() => onSelected());
    }

    /// <summary>
    /// 選択状態を設定する
    /// </summary>
    public void SetSelected(bool selected)
    {
        _selectIcon.SetActive(selected);
    }
}