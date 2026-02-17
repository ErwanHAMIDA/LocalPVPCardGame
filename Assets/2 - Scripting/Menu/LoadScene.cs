using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;


public class LoadScene : MonoBehaviour
{
    [SerializeField] private string scenePath;

    [Header("Loading")]
    [SerializeField] private LoadSceneMode loadMode = LoadSceneMode.Single;
    [SerializeField] private bool loadAsync;

    public void Load()
    {
        if (string.IsNullOrWhiteSpace(scenePath))
        {
            Debug.LogError($"[{nameof(LoadScene)}] Aucune scène assignée sur '{name}'.", this);
            return;
        }

        if (loadAsync)
            SceneManager.LoadSceneAsync(scenePath, loadMode);
        else 
            SceneManager.LoadScene(scenePath, loadMode);
    }
}
