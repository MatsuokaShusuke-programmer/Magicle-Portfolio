using UnityEngine;

/// <summary>
/// マップのイベントを管理するデータ
/// </summary>
[CreateAssetMenu(
    fileName = "EventData",
    menuName = "ScriptableObjects/Map/EventData"
)]
public class MapEventData:ScriptableObject
{
    [Tooltip("名前\n"+
    "プログラムでは使わない")]
    [SerializeField]
    string _name;

    [Header("UI")]
    [Tooltip("イベントテキスト")]
    [TextArea(3,10)]
    public string[] Pages = new string[3];

    [Tooltip("選択肢")]
    [TextArea(1,3)]
    public string[] Choices = new string[3];

    [Header("取得できる魔法")]
    public int[] IDs = new int[2];
}
