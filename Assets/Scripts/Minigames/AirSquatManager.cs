using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class AirSquatManager : MonoBehaviour
{
    [Header("UI Components")]
    public Slider powerBar;
    public Slider progressBar;              // progress latihan
    public Text timerText;                  // UI timer (opsional)
    public GameObject STRbar;
    public GameObject STAbar;
    public GameObject FLEXbar;
    public GameObject CTRLbar;
    public GameObject SPDbar;

    [Header("Animation")]
    public Animator clientAnimator;

    [Header("Gameplay Settings")]
    public float fillSpeed = 20f;          // kecepatan isi bar
    public float drainSpeed = 20f;         // kecepatan bar turun
    public float trainingDuration = 10f;    // durasi latihan
    public float goalProgress = 1f;         // target progress (1 = full bar)
    public bool isPeak =false;

    private float powerValue = 0f;
    public float progressValue = 0f;
    public float progressbarValue;
    private float timer;

    [Header("ClientStats")]
    public int clientStrength;
    public int clientStamina;
    public int clientFlexibility;
    public int clientControl;
    public int clientSpeed;
    public int clientFatigue;

    public BudiStatsDummy budiStats;
    public TrainingData trainingdata;
    public ScheduleManager Smanager;

    void Start()
    {
        timer = trainingDuration;

        if (powerBar != null) powerBar.value = 0;
        if (progressBar != null) progressBar.value = 0;
        clientStrength = budiStats.budiClientStats.Strength;
        clientStamina = budiStats.budiClientStats.Stamina;
        clientFlexibility = budiStats.budiClientStats.Flexibility;
        clientControl = budiStats.budiClientStats.Control;
        clientSpeed = budiStats.budiClientStats.Speed;
        clientFatigue = budiStats.budiClientStats.Fatigue;
        statsBar();
    }

    void Update()
    {
        HandlePowerInput();
        UpdateProgress();
        UpdateTimer();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToGym();
        }
        clientAnimator.SetFloat("power", powerValue);
    }

    void HandlePowerInput()
    {
        if (Input.GetKey(KeyCode.Space)) { 
            Debug.Log("Space key is held down.");
            powerValue += fillSpeed * Time.deltaTime;
        } 
        else 
        {
            powerValue -= drainSpeed * Time.deltaTime;
        }

        powerValue = Mathf.Clamp01(powerValue);

        powerBar.value = powerValue;

        if (clientAnimator != null)
            clientAnimator.SetFloat("power", powerValue);
    }

    void UpdateProgress()
    {
        if(powerValue == 1 && isPeak == false)
        {
            progressValue += 1;

            progressbarValue = progressValue / 10;
            progressBar.value = progressbarValue;
            stateSwitcher();
        }
        if (powerValue == 0 && isPeak == true) 
        {
            stateSwitcher();
        }

        if (progressValue >= goalProgress)
        {
            FinishMinigame(); 
        }
    }
    void UpdateTimer()
    {
        timer -= Time.deltaTime;

        if (timerText != null)
            timerText.text = timer.ToString("F1");

        if (timer <= 0)
        {
            // timer habis → tentukan success
            if (progressValue > 0.7f) FinishMinigame();   // Good
            else if (progressValue > 0.3f) FinishMinigame();   // Fail (ringan)
            else FinishMinigame();   // Fail (buruk)
        }
    }
    void FinishMinigame()
    {
        applyUpgradeStats();
        advanceDay2();
        ReturnToGym();
    }
    void ReturnToGym()
    {
        SceneManager.LoadScene(1);
    }

    public void applyUpgradeStats()
    {
        budiStats.budiClientStats.Strength += trainingdata.STRgain;
        budiStats.budiClientStats.Stamina += trainingdata.STMgain;
        budiStats.budiClientStats.Flexibility += trainingdata.FLXgain;
        budiStats.budiClientStats.Control += trainingdata.CONgain;
        budiStats.budiClientStats.Speed += trainingdata.SPDgain;
        budiStats.budiClientStats.Fatigue += trainingdata.FTGgain;
    }

    void statsBar()
    {
        STRbar.GetComponentInChildren<TextMeshProUGUI>().text = "Strength: " + clientStrength.ToString();
        STAbar.GetComponentInChildren<TextMeshProUGUI>().text = "Stamina: " + clientStamina.ToString();
        FLEXbar.GetComponentInChildren<TextMeshProUGUI>().text = "Flexibility: " + clientFlexibility.ToString();
        CTRLbar.GetComponentInChildren<TextMeshProUGUI>().text = "Control: " + clientControl.ToString();
        SPDbar.GetComponentInChildren<TextMeshProUGUI>().text = "Speed: " + clientSpeed.ToString();
        STRbar.GetComponentInChildren<Slider>().value = clientStrength / 100f;
        STAbar.GetComponentInChildren<Slider>().value = clientStamina / 100f;
        FLEXbar.GetComponentInChildren<Slider>().value = clientFlexibility / 100f;
        CTRLbar.GetComponentInChildren<Slider>().value = clientControl / 100f;
        SPDbar.GetComponentInChildren<Slider>().value = clientSpeed / 100f;
    }
    void stateSwitcher()
    {
        if(isPeak)
            isPeak = false;
        else
            isPeak = true;
    }

    public void advanceDay2()
    {
        Time.timeScale = 1;
        DayManager.currentDay += 1;
        DayManager.dayCount++;
        DayManager.dayLimit--;
        if (DayManager.currentDay > 6)
        {
            DayManager.currentDay = 0; // Reset to day 1 after day 7
        }
        DayManager.currentTraining = budiStats.budiSchedule.dailySchedules[DayManager.currentDay];
        Debug.Log(DayManager.currentTraining);
    }
}
