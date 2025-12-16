using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ManagementUIController : MonoBehaviour
{
    [Header("Profile")]
    public GameObject profilePanel;
    public GameObject Name;
    public GameObject STR;
    public GameObject STM;
    public GameObject FLX;
    public GameObject CON;
    public GameObject FTG;
    [Header("Jadwal")]
    public GameObject jadwalPanel;

    public BudiStats budiStats;
    void Start()
    {
        
    }
    void Update()
    {
        statsProfile();
    }

    public void ShowProfilePanel()
    {
        profilePanel.SetActive(true);
        jadwalPanel.SetActive(false);
    }
    public void ShowJadwalPanel()
    {
        profilePanel.SetActive(false);
        jadwalPanel.SetActive(true);
    }

    public void closeUI()
    {
        this.gameObject.SetActive(false);
    }

    void statsProfile()
    {
        Name.GetComponentInChildren<TextMeshProUGUI>().text = "Nama: " + budiStats.budiClientStats.ClientName;
        STR.GetComponentInChildren<TextMeshProUGUI>().text = "Strength: " + budiStats.budiClientStats.Strength.ToString();
        STM.GetComponentInChildren<TextMeshProUGUI>().text = "Stamina: " + budiStats.budiClientStats.Stamina.ToString();
        FLX.GetComponentInChildren<TextMeshProUGUI>().text = "Flexibility: " + budiStats.budiClientStats.Flexibility.ToString();
        CON.GetComponentInChildren<TextMeshProUGUI>().text = "Control: " + budiStats.budiClientStats.Control.ToString();
        FTG.GetComponentInChildren<TextMeshProUGUI>().text = "Fatigue: " + budiStats.budiClientStats.Fatigue.ToString();
    }
}
