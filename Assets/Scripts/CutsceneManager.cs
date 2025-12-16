using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [Header("Settings")]
    public List<Sprite> cutsceneImages;
    public float fadeDuration = 0.5f;

    [Header("References")]
    public Image displayImage;       // Tempat menampilkan gambar
    public GameObject cutsceneCanvas; // Object Canvas Cutscene itu sendiri
    public GameObject gameplayUI;     // Object Canvas Gameplay (Health, Duit, dll)

    private int currentIndex = 0;
    private bool isFading = false;

    void Start()
    {
        // 1. Matikan UI Gameplay supaya bersih
        if(gameplayUI != null) gameplayUI.SetActive(false);
        
        // 2. Pastikan Cutscene Nyala
        cutsceneCanvas.SetActive(true);

        // 3. Mulai slide pertama
        if (cutsceneImages.Count > 0)
        {
            displayImage.sprite = cutsceneImages[0];
            displayImage.canvasRenderer.SetAlpha(0f);
            displayImage.CrossFadeAlpha(1f, fadeDuration, false);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextSlide();
        }    
    }

    public void NextSlide()
    {
        if (isFading) return;
        StartCoroutine(TransitionToNext());
        Debug.Log("nextslide");
    }

    IEnumerator TransitionToNext()
    {
        isFading = true;

        // Fade Out gambar lama
        displayImage.CrossFadeAlpha(0f, fadeDuration, false);
        yield return new WaitForSeconds(fadeDuration);

        currentIndex++;

        if (currentIndex < cutsceneImages.Count)
        {
            // Ganti ke gambar baru & Fade In
            displayImage.sprite = cutsceneImages[currentIndex];
            displayImage.CrossFadeAlpha(1f, fadeDuration, false);
            yield return new WaitForSeconds(fadeDuration);
            isFading = false;
        }
        else
        {
            // === CUTSCENE SELESAI ===
            EndCutscene();
        }
    }

    void EndCutscene()
    {
        // 1. Matikan Canvas Cutscene
        cutsceneCanvas.SetActive(false);

        // 2. Nyalakan UI Gameplay
        if(gameplayUI != null) gameplayUI.SetActive(true);

        // Opsional: Jika kamu punya script 'GameManager' untuk mulai tutorial, panggil di sini.
        Debug.Log("Game Dimulai!");

        SceneManager.LoadScene(1);
    }
}