using UnityEngine;

// MapNodeSO.cs © ‹ŒMapRout‚ğScriptableObject‰»
[CreateAssetMenu(menuName = "Map/Node")]
public class MapNodeSO : ScriptableObject
{
    public MapRoutType Type;
    public MapNodeSO[] NextNodes;

    [Header("Contents")]
    public BattleSO BattleData;
    public ShopSO ShopData;
    public EventSO EventData;

}
