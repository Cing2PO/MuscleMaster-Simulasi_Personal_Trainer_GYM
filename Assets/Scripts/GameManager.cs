using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Transition Settings")]
    public float transitionDelay = 0.5f; // delay sebelum load scene baru
    public string previousScene;         // menyimpan nama scene sebelumnya
    [SerializeField] private CanvasGroup fadeCanvas;

    private void Awake()
    {
        // Pastikan GameManager cuma satu dan tidak hilang antar scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReturnToPreviousScene()
    {
        if (!string.IsNullOrEmpty(previousScene))
        {
            Debug.Log($"Returning to scene: {previousScene}");
            SceneManager.LoadScene(previousScene);
        }
        else
        {
            Debug.LogWarning("No previous scene to return to!");
        }
    }


}
