using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance;

    private InputManager _inputManager;
    
    /// <summary>
    /// シングルトン
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _inputManager = InputManager.Ins;
    }


    /// テスト用ボタン
    public void NextSceneButton()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int sceneCount = Enum.GetValues(typeof(SceneType)).Length;
        int nextSceneIndex = (currentSceneIndex + 1) % sceneCount;
    }

    public void TestButton(int sceneIndex)
    {
    }
    // テスト用ボタンここまで


    /// <summary>
    /// シーンを変更する
    /// </summary>
    /// <param name="sceneType">シーンの種類</param>
    public void SceneChange(SceneType sceneType)
    {
        SceneManager.LoadScene((int)sceneType);
    }

    /// <summary>
    /// シーンを変更する
    /// </summary>
    /// <param name="sceneIndex">シーンのインデックス</param>
    public void SceneChange(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

//test

}
public enum SceneType
{
    Title = 0,
    Game_Map,
    Game_Battle,
    Game_Event,
    Clear,
}
