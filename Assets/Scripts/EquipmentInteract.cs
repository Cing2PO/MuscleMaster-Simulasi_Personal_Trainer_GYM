using UnityEngine;
using UnityEngine.SceneManagement;

public class EquipmentInteract : MonoBehaviour
{

    public void Interact()
    {
        SceneManager.LoadScene("BenchPressMinigame");
    }
}
