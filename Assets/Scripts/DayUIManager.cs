using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DayUIManager : MonoBehaviour
{
    public TextMeshProUGUI hari;
    public TextMeshProUGUI sisaHari;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        sisaHari.text = "hari tersisa: " + DayManager.dayLimit;
        switch (DayManager.currentDay)
        {
            case 0:
                hari.text = "Hari ke" + DayManager.dayCount + ": Senin";
                break;
            case 1:
                hari.text = "Hari ke" + DayManager.dayCount + ": Selasa";
                break;
            case 2:
                hari.text = "Hari ke" + DayManager.dayCount + ": Rabu";
                break;
            case 3:
                hari.text = "Hari ke" + DayManager.dayCount + ": Kamis";
                break;
            case 4:
                hari.text = "Hari ke" + DayManager.dayCount + ": Jumat";
                break;
            case 5:
                hari.text = "Hari ke" + DayManager.dayCount + ": Sabtu";
                break;
            case 6:
                hari.text = "Hari ke" + DayManager.dayCount + ": Minggu";
                break;
        }

    }

}
