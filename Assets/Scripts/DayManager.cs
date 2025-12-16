using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DayManager : MonoBehaviour
{
    public static DayManager instance;
    public static int currentDay = 1;
    public static string currentTraining;
    public static int dayCount;
    public static int dayLimit;

    public BudiStats budiStats;
    public GameObject fade;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        dayCount = 1;
        currentDay = 0;
        dayLimit = budiStats.budiClientStats.dayLimit;
        currentTraining = budiStats.budiSchedule.dailySchedules[currentDay];
    }

    // Update is called once per frame
    void Update()
    {

    }

}
