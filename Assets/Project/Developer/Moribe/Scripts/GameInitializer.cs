using UnityEngine;

public class GameInitializer : SceneSingleton<GameInitializer>
{
    protected override void Awake()
    {
        base.Awake();
        InitializeGame();
    }

    /// <summary>
    /// ゲームの初期化
    /// </summary>
    void InitializeGame()
    {
        Debug.Log("InitializeGame");
        InitializePlayer();
        InitializeInventory();
        InitializeProgress();
    }

    /// <summary>
    /// プレイヤーの初期化
    /// </summary>
    void InitializePlayer()
    {
        PlayerManager.Ins.Initialize();
    }

    /// <summary>
    /// インベントリの初期化
    /// </summary>
    void InitializeInventory()
    {
    }

    /// <summary>
    /// 進行の初期化
    /// </summary>
    void InitializeProgress()
    {
    }
}
