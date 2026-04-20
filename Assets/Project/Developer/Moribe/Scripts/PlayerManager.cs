using UnityEngine;

public class PlayerManager : PersistentSingleton<PlayerManager>
{
    protected override void Awake()
    {
        base.Awake();
    }

    public Player Player{get; private set;}

    [Header("Player Stats")]
    [SerializeField] private string _playerName = "TestPlayer";
    [SerializeField] private CharacterType _playerType = CharacterType.Player;
    [SerializeField] private int _playerMaxHp = 100;
    [SerializeField] private int _playerAttack = 10;

    /// <summary>
    /// プレイヤーを初期化する。
    /// ゲームの初期化時に呼び出す。
    /// </summary>
    public void Initialize()
    {
        Player = new Player(_playerName, _playerType, _playerMaxHp, _playerAttack);
    }
}
