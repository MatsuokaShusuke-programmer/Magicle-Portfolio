using UnityEngine;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    [SerializeField] private MapNodeIcon[] _allNodeIcons;


    [SerializeField] private Button _buttonPrefab;
    [SerializeField] private Transform _buttonParent;
    private UINavigator _uiNavigator;

    private void Start()
    {
        _uiNavigator = UINavigator.Ins;

        ShowReachableNodes();
    }

    public void ShowReachableNodes()
    {
        _uiNavigator.ClearButtons();

        var reachableNodes = MapController.Ins.GetReachableNodes();

        foreach (var nodeButton in _allNodeIcons)
        {
            bool isReachable = System.Array.Exists(
                reachableNodes, n => n == nodeButton.NodeData
            );

        nodeButton.SetUp(isReachable);

            if (isReachable)
            {
                _uiNavigator.AddButton(nodeButton.GetComponent<Button>());
            }
        }
    }
}
