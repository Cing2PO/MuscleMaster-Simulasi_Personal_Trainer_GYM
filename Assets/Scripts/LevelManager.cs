using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void sceneLoader(int index)
    {
        SceneManager.LoadScene(index);
    }
    public void exitGame()
    {
        Application.Quit();
    }
}
