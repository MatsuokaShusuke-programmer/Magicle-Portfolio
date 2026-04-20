using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 入力全般
/// </summary>
public class InputManager:PersistentSingleton<InputManager>
{
    [SerializeField]
    float _deadZone = 0.1f;

    //---Player---
    public Direction8Way CurrentLeftStickDirection8Way { get; private set; }
        = Direction8Way.Neutral;
    public Direction8Way CurrentRightStickDirection8Way { get; private set; }
        = Direction8Way.Neutral;

    //直前のスティック入力
    public Direction8Way PreviousLeftStickDirection8Way { get; private set; }
        = Direction8Way.Neutral;
    public Direction8Way PreviousRightStickDirection8Way { get; private set; }
        = Direction8Way.Neutral;

    //ロックオンの入力方向
    public int LockOnDirection { get; private set; }

    public bool IsHeal { get; private set; }

    //---UI---
    //選択の入力
    public Direction4Way CurrentNavigationDirection4Way { get; private set; }

    public bool IsEastButtonDown { get; private set; }
    public bool IsSouthButtonDown { get; private set; }

    //---Player---
    Vector2 _currentLeftStick, _currentRightStick;

    //---UI---
    Vector2 _currentNavigationDirection4Way;

    float _currentStickRad;//現在のスティックの角度
    float _sectorRad8Way;//8方向あたりの判定角度
    float _sectorRad4Way;//4方向あたりの判定角度

    float _pi;
    int _index;//どの方向かを決めるインデクス

    public delegate void InputActionEvent();

    public event InputActionEvent OnLockEnemy;

    public event InputActionEvent OnLockPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _pi=Mathf.PI;

        _sectorRad8Way=2*_pi/8;
        _sectorRad4Way=2*_pi/4;
    }

    // Update is called once per frame
    void Update()
    {
        if(SceneLoadingSystem.Instance != null &&SceneLoadingSystem.Instance.IsLoading)
        {
            return;
        }

        //---Player
        PreviousLeftStickDirection8Way=CurrentLeftStickDirection8Way;
        PreviousRightStickDirection8Way=CurrentRightStickDirection8Way;
        CurrentLeftStickDirection8Way=UpdateStickDirection8Way(_currentLeftStick);
        CurrentRightStickDirection8Way=UpdateStickDirection8Way(_currentRightStick);

        //---UI---
        CurrentNavigationDirection4Way
            =UpdateNavigationDirection4Way(_currentNavigationDirection4Way);
    }

    void LateUpdate()
    {
        if(SceneLoadingSystem.Instance!=null&&SceneLoadingSystem.Instance.IsLoading)
        {
            return;
        }

        //---ボタンのリセット---
        //---Player---
        IsEastButtonDown=false;

        //---UI---
        IsSouthButtonDown=false;
    }

    //---Player---
    /// <summary>
    /// スティックの方向の更新
    /// </summary>
    /// <param name="stick">スティックのベクトル</param>
    /// <returns>スティックの方向</returns>
    Direction8Way UpdateStickDirection8Way(Vector2 stick)
    {
        //デッドソーン以下ならニュートラル
        if(stick.sqrMagnitude<=_deadZone*_deadZone)
        {
            return Direction8Way.Neutral;
        }

        //スティックの倒した角度を計算
        //計算を楽にするため0~2πにする
        _currentStickRad=Mathf.Atan2(stick.y,stick.x)+_pi;

        _index=(int)((_currentStickRad+_sectorRad8Way/2)/_sectorRad8Way)%8;
        switch(_index)
        {
            case 0: return Direction8Way.Left;
            case 1: return Direction8Way.DownLeft;
            case 2: return Direction8Way.Down;
            case 3: return Direction8Way.DownRight;
            case 4: return Direction8Way.Right;
            case 5: return Direction8Way.UpRight;
            case 6: return Direction8Way.Up;
            case 7: return Direction8Way.UpLeft;
        }

        Debugger.LogError("UpdateStickDirection8Wayがエラー");
        return Direction8Way.Neutral;
    }

    //---UI---
    Direction4Way UpdateNavigationDirection4Way(Vector2 input)
    {
        //デッドソーン以下ならニュートラル
        if(input.sqrMagnitude<=_deadZone*_deadZone)
        {
            return Direction4Way.Neutral;
        }

        //スティックの倒した角度を計算
        //計算を楽にするため0~2πにする
        _currentStickRad=Mathf.Atan2(input.y,input.x)+_pi;

        _index=(int)((_currentStickRad+_sectorRad4Way/2)/_sectorRad4Way)%4;
        switch(_index)
        {
            case 0: return Direction4Way.Left;
            case 1: return Direction4Way.Down;
            case 2: return Direction4Way.Right;
            case 3: return Direction4Way.Up;
        }

        Debugger.LogError("UpdateStickDirection8Wayがエラー");
        return Direction4Way.Neutral;
    }


    //---Player---
    /// <summary>
    /// Lスティックのベクトルを取得
    /// PlayerInputから呼ばれる
    /// </summary>
    public void OnLStick(InputAction.CallbackContext context)
    {
        _currentLeftStick=context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Rスティックのベクトルを取得
    /// PlayerInputから呼ばれる
    /// </summary>
    public void OnRStick(InputAction.CallbackContext context)
    {
        _currentRightStick=context.ReadValue<Vector2>();
    }

    /// <summary>
    /// ロックオンの入力を取得
    /// L:-1,R:1
    /// Player Inputから呼ばれる
    /// </summary>
    public void OnLockOn(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnLockEnemy?.Invoke();
        }
    }

    public void IsHealing(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnLockPlayer?.Invoke();
        }
    }

    //---UI---
    /// <summary>
    /// 選択の入力を取得
    /// Player Inputから呼ばれる
    /// </summary>
    public void OnNavigate(InputAction.CallbackContext context)
    {
        _currentNavigationDirection4Way=context.ReadValue<Vector2>();
    }

    /// <summary>
    /// EastButtonを押したか取得
    /// Player Inputから呼ばれる
    /// </summary>
    public void OnCancel(InputAction.CallbackContext context)
    {
        IsEastButtonDown=context.performed;
    }

    /// <summary>
    /// SuthButtonDownを押したかを取得
    /// Player Inputから呼ばれる
    /// </summary>
    public void OnSubmit(InputAction.CallbackContext context)
    {
        IsSouthButtonDown=context.performed;
    }
}
