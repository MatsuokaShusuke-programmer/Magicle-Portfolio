using System;
using System.Threading.Tasks;
using UnityEngine;
public class MapController : PersistentSingleton<MapController>
{
    [SerializeField] private MapGraphSO _mapGraph;
    public MapNodeSO CurrentNode { get; private set; }

    [SerializeField] private MapPlayerIcon _playerIcon;

    public Vector2 LastPlayerIconPosition { get; private set; } = new Vector2(-9999, -9999);

    public async Task MoveToNodeAsync(MapNodeSO node, Vector2 targetPosition)
    {
        if (!IsReachable(node)) return;

        UINavigator.Ins.SetAllButtonsInteractable(false);
        if (MapPlayerIcon.Ins != null)
        {
            LastPlayerIconPosition = await MapPlayerIcon.Ins.MoveToAsync(targetPosition); // •Ô‚è’l‚ð•Û‘¶
        }

        CurrentNode = node;
        await SceneLoadingSystem.Instance.LoadSceneAsync(GetSceneIndex(node.Type));
    }

    protected override void Awake()
    {
        base.Awake();
        CurrentNode = _mapGraph.StartNode;
    }

    public async Task ReturnToMapAsync()
    {
        await SceneLoadingSystem.Instance.LoadSceneAsync(SceneIndex.Map);
    }
    public MapNodeSO[] GetReachableNodes()
    {
        return CurrentNode.NextNodes;
    }
    private bool IsReachable(MapNodeSO node)
    {
        foreach (var n in CurrentNode.NextNodes)
        {
            if (n == node) return true;
        }
        return false;
    }
    private int GetSceneIndex(MapRoutType type) => type switch
    {
        MapRoutType.Battle => SceneIndex.Battle,
        MapRoutType.Shop => SceneIndex.Shop,
        MapRoutType.Event => SceneIndex.Event,
        MapRoutType.Finish => SceneIndex.Finish,
        _ => throw new ArgumentOutOfRangeException()
    };
}