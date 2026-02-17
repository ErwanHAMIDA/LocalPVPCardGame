using UnityEngine;

public class MenuScript : MonoBehaviour
{
    [Header("Panels (drag & drop)")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Startup")]
    [Tooltip("Si activé, force l'affichage du menu principal au démarrage.")]
    [SerializeField] private bool startOnMainMenu = true;

    private void Awake()
    {
        if (startOnMainMenu)
            ShowMain();
    }

    public void ShowMain()
    {
        SetActivePanel(mainPanel);
    }

    public void ShowOptions()
    {
        SetActivePanel(optionsPanel);
    }

    public void ShowCredits()
    {
        SetActivePanel(creditsPanel);
    }

    public void BackToMain()
    {
        ShowMain();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetActivePanel(GameObject target)
    {
        if (mainPanel == null || optionsPanel == null || creditsPanel == null)
        {
            Debug.LogError($"[{nameof(MenuScript)}] Un ou plusieurs panels ne sont pas assignés sur '{name}'.", this);
            // On continue quand même : ça permet d'utiliser seulement 2 panels si besoin.
        }

        if (mainPanel != null) mainPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        if (target != null)
            target.SetActive(true);
        else
            Debug.LogWarning($"[{nameof(MenuScript)}] Panel cible null sur '{name}'.", this);
    }
}

