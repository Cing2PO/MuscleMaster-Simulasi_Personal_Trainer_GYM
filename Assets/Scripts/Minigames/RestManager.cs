using UnityEngine;
using UnityEngine.SceneManagement;

public class RestManager : MonoBehaviour
{
    public BudiStatsDummy budistats;
    public TrainingData rest;
    void Start()
    {
        budistats.budiClientStats.Fatigue = -rest.FTGgain;
        SceneManager.LoadScene(1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
