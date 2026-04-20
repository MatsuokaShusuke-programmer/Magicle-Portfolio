using UnityEngine;

/// <summary>
/// マップを管理するデータ
/// </summary>
[CreateAssetMenu(
    fileName = "MapData",
    menuName = "ScriptableObjects/Map/MapData"
)]
public class MapData : ScriptableObject
{
    [Tooltip("名前\n"+
       "プログラムでは使わない")]
    [SerializeField]
    string _name;

    [Header("マス")]
    public MapRout[] MapRouts=new MapRout[3];
}
