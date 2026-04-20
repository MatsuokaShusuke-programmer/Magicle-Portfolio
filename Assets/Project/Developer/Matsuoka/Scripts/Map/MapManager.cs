using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// マップデータを持ってる
/// </summary>
public class MapManager : PersistentSingleton<MapManager>
{
    public MapData MapData;

    //現在のマップのインデックス
    public int CurrentMapIndex { get; private set; } = 0;

    void Update()
    {
        JumpToEventTest();
    }

    /// <summary>
    /// デバッグ用<br></br>
    /// Zキーを押すと、イベントシーンへ遷移
    /// </summary>
    void JumpToEventTest()
    {
        if(!Input.GetKeyDown(KeyCode.Z))return;

        CurrentMapIndex=13;
        SceneManager.LoadScene("EventSystemTest");
    }
}
