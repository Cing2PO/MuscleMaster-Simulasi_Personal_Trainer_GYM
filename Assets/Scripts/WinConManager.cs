using UnityEngine;

public class WinConManager : MonoBehaviour
{
    public BudiStats budistats;
    public GameObject GameWinUI;
    public GameObject GameOverUI;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        winCon();
        loseCon();
    }

    void winCon()
    {
        if(budistats.budiClientStats.Stamina >= 100)
        {
            GameWinUI.SetActive(true);
        }
    }

    void loseCon()
    {
        if (budistats.injured||DayManager.dayLimit <= 0)
        {
            GameOverUI.SetActive(true);
        }
    }
}
