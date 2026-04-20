using System;
using UnityEngine;

/// <summary>
/// マップのルート
/// </summary>
[Serializable]
public class MapRout
{
    //3種類のDataのどれか1つの変数
    [SerializeField]
    public MapRoutType _type;
    [Header("マス")]
    [Tooltip(
        "MapBattleData,MapEventData,MapShopDataのいずれかをセット"
    )]
    public ScriptableObject NodeData;

    [Header("次のマス")]
    public int[] NextNodeDataIndexes=new int[1];
}

public enum MapRoutType
{
    Battle,
    Event,
    Shop,
    Finish,
}
