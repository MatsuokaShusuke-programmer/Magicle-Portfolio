using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapNodeIcon : MonoBehaviour
{
    [SerializeField] private MapNodeSO _nodeData;
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _label;

    [SerializeField] private Image _iconImage;
    [SerializeField] private Color _reachableColor = Color.white;
    [SerializeField] private Color _unreachableColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    public MapNodeSO NodeData => _nodeData;

    public void SetUp(bool isReachable)
    {
        // gameObject.SetActive(isReachable);

        if(_iconImage != null)
        {
            _iconImage.color = isReachable ? _reachableColor : _unreachableColor;
        }

        _button.interactable = isReachable;

        if (!isReachable)
        {
            return;
        }

        // _label.text = _nodeData.Type.ToString();
        _button.onClick.RemoveAllListeners();

        _button.onClick.AddListener(async () =>
            await MapController.Ins.MoveToNodeAsync(_nodeData, _button.GetComponent<RectTransform>().anchoredPosition)
        );
    }
}
