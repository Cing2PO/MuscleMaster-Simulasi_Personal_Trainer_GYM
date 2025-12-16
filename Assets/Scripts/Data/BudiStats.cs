using UnityEngine;

public class BudiStats : MonoBehaviour
{
    public Schedule budiSchedule;
    public ClientStats budiClientStats;
    public bool injured = false;

    void Start()
    {
        //budiClientStats.Strength = 5;
       // budiClientStats.Stamina = 5;
       // budiClientStats.Flexibility = 5;
       // budiClientStats.Control = 5;
       // budiClientStats.Speed = 5;
       // budiClientStats.Fatigue = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (budiClientStats.Fatigue >= 100)
        {
            injured = true;
        }
        else
        {
            injured = false;
        }
    }

    
}
