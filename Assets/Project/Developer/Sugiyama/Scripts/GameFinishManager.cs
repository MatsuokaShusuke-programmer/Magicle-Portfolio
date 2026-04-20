using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class GameFinishManager : SceneSingleton<GameFinishManager>
{
    void Update()
    {
        if (Gamepad.current == null) return;

        foreach (var control in Gamepad.current.allControls)
        {
            if (control is ButtonControl button && button.wasPressedThisFrame)
            {
                R.Ins.ResetAll();
                return;
            }
        }
    }
}