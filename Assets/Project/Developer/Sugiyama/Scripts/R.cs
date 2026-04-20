using UnityEngine;

public class R : PersistentSingleton<R>
{
    [SerializeField] float _holdTime = 3f;
    float _currentHoldTime = 0f;

    void Update()
    {
        if (SceneLoadingSystem.Instance != null && SceneLoadingSystem.Instance.IsLoading) return;

        if (Input.GetKey(KeyCode.R))
        {
            _currentHoldTime += Time.deltaTime;
            if (_currentHoldTime >= _holdTime)
            {
                _currentHoldTime = 0f;
                ResetAll();
            }
        }
        else
        {
            _currentHoldTime = 0f;
        }
    }

    public void ResetAll()
    {
        if (PlayerInventory.Instance != null) Destroy(PlayerInventory.Instance.gameObject);
        if (PlayerManager.Ins != null) Destroy(PlayerManager.Ins.gameObject);
        if (PlayerView.Ins != null) Destroy(PlayerView.Ins.gameObject);
        if (MagicEvaluator.Ins != null) Destroy(MagicEvaluator.Ins.gameObject);
        if (SceneLoadingSystem.Instance != null) Destroy(SceneLoadingSystem.Instance.gameObject);
        if (MapController.Ins != null) Destroy(MapController.Ins.gameObject); // Å© í«â¡
        Destroy(gameObject);
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneIndex.Title);
    }
}