using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ReturnToGymButton : MonoBehaviour
{
    public Button returnButton;

    void Start()
    {
        returnButton.onClick.AddListener(() => {
            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToPreviousScene();
            else
                SceneManager.LoadScene("GYMIndoor");
        });
    }
}
