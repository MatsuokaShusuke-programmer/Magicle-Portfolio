using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadingSystem : MonoBehaviour
{
    public static SceneLoadingSystem Instance = null;

    [SerializeField] SceneChangeEffect overlay;
    [SerializeField] float fadeTime = 0.8f;

    bool isLoading = false;
    public bool IsLoading => isLoading;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else Destroy(this);
    }

    /// <summary>
    /// シーンを非同期で読み込み、フェードアウト後に切り替える
    /// </summary>
    public async Task LoadSceneAsync(int sceneIndex)
    {
        if (isLoading) return;
        isLoading = true; // ← 最初に立てる

        if (overlay) overlay.OverlayFade(fadeTime, true);
        await Task.Delay((int)(fadeTime * 1000));

        var operation = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Single);
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            if (operation.progress >= 0.9f)
                operation.allowSceneActivation = true;
            await Task.Yield();
        }

        if (overlay) overlay.OverlayFade(fadeTime, false);
        await Task.Delay((int)(fadeTime * 500));
        isLoading = false;
    }

    public void SetLoading(bool value)
    {
        isLoading = value;
    }
}