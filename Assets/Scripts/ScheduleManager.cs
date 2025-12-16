using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScheduleManager : MonoBehaviour
{
    public enum TrainingTYpe
    {
        BenchPress,
        AirSquat,
        Cycling,
        Treadmill,
        Crunch,
        Rest
    }

    public int selectedDays;
    public TrainingTYpe trainingType;
    public BudiStats budiStats;
    public TMP_Dropdown trainingDropdown;


    [Header("UI Elements")]
    public GameObject senin;
    public GameObject selasa;
    public GameObject rabu;
    public GameObject kamis;
    public GameObject jumat;
    public GameObject sabtu;
    public GameObject minggu;
    public Button nextdayButton;
    public GameObject fade;

    [Header("ref")]
    public DayManager dayManager;
    void Start()
    {
        trainingDropdown = GetComponentInChildren<TMP_Dropdown>();
        trainingDropdown.ClearOptions();
        trainingDropdown.AddOptions(new List<string>(System.Enum.GetNames(typeof(TrainingTYpe))));
        trainingDropdown.onValueChanged.AddListener(onDropdownValueChanged);
        dayManager = FindFirstObjectByType<DayManager>();
        Debug.Log("aaa");
    }

    // Update is called once per frame
    void Update()
    {
        updateJadwal();
    }

    public void selectDays(int days)
    {
        selectedDays = days;
    }
    void makeSchedule(TrainingTYpe trainingType)
    {
        switch (trainingType)
        {
            case TrainingTYpe.BenchPress:
                Debug.Log("Bench Press selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "BenchPress";
                break;
            case TrainingTYpe.AirSquat:
                Debug.Log("Air Squat selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "AirSquat";
                break;
            case TrainingTYpe.Cycling:
                Debug.Log("Cycling selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "Cycling";
                break;
            case TrainingTYpe.Treadmill:
                Debug.Log("Treadmill selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "Treadmill";
                break;
            case TrainingTYpe.Crunch:
                Debug.Log("Crunch selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "Crunch";
                break;
            case TrainingTYpe.Rest:
                Debug.Log("Rest selected");
                budiStats.budiSchedule.dailySchedules[selectedDays] = "Rest";
                break;
        }
    }

    public void onDropdownValueChanged(int index)
    {
        trainingType = (TrainingTYpe)index;
        Debug.Log("Selected training type: " + trainingType.ToString());
        makeSchedule(trainingType);
    }

    void updateJadwal()
    {
        senin.GetComponentInChildren<TextMeshProUGUI>().text = "Senin: " + "\n" + budiStats.budiSchedule.dailySchedules[0];
        selasa.GetComponentInChildren<TextMeshProUGUI>().text = "Selasa: " + "\n" + budiStats.budiSchedule.dailySchedules[1];
        rabu.GetComponentInChildren<TextMeshProUGUI>().text = "Rabu: " + "\n" + budiStats.budiSchedule.dailySchedules[2];
        kamis.GetComponentInChildren<TextMeshProUGUI>().text = "Kamis: " + "\n" + budiStats.budiSchedule.dailySchedules[3];
        jumat.GetComponentInChildren<TextMeshProUGUI>().text = "Jumat: " + "\n" + budiStats.budiSchedule.dailySchedules[4];
        sabtu.GetComponentInChildren<TextMeshProUGUI>().text = "Sabtu: " + "\n" + budiStats.budiSchedule.dailySchedules[5];
        minggu.GetComponentInChildren<TextMeshProUGUI>().text = "Minggu: " + "\n" + budiStats.budiSchedule.dailySchedules[6];
    }

    public void advanceDay()
    {
        Time.timeScale = 1;
        DayManager.currentDay += 1;
        DayManager.dayCount++;
        DayManager.dayLimit--;
        if (DayManager.currentDay > 6)
        {
            DayManager.currentDay = 0; // Reset to day 1 after day 7
        }
        budiStats = FindFirstObjectByType<BudiStats>();
        DayManager.currentTraining = budiStats.budiSchedule.dailySchedules[DayManager.currentDay];
        Debug.Log(DayManager.currentTraining);
        StartCoroutine(fadeScreen());

    }


    IEnumerator fadeScreen()
    {
        fade.SetActive(true);
        yield return new WaitForSeconds(2);
        fade.SetActive(false);
    }
}
