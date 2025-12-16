using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetManager : MonoBehaviour
{
    public BudiStatsDummy budistats;
    void Start()
    {
        budistats.budiClientStats.Strength = 5;
        budistats.budiClientStats.Stamina = 5;
        budistats.budiClientStats.Flexibility = 5;
        budistats.budiClientStats.Control = 5;
        budistats.budiClientStats.Speed = 5;
        budistats.budiClientStats.Fatigue = 0;

        SceneManager.LoadScene(1);
    }
}
