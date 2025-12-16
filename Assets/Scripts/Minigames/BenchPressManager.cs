using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class BenchPressMinigame : MonoBehaviour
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
    public float fillSpeed = 0.7f;          // kecepatan isi bar
    public float drainSpeed = 0.4f;         // kecepatan bar turun
    public float trainingDuration = 10f;    // durasi latihan
    public float goalProgress = 1f;         // target progress (1 = full bar)

    private float powerValue = 0f;
    private float progressValue = 0f;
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
        if(powerValue == 1)
        {
            float gain = powerValue * 0.5f * Time.deltaTime;
            progressValue += gain;

            progressValue = Mathf.Clamp01(progressValue);
            progressBar.value = progressValue;
        }
        if (progressValue >= goalProgress)
        {
            FinishMinigame(2); // successLevel = 2 (perfect)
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
            if (progressValue > 0.7f) FinishMinigame(1);   // Good
            else if (progressValue > 0.3f) FinishMinigame(0);   // Fail (ringan)
            else FinishMinigame(0);   // Fail (buruk)
        }
    }
    void FinishMinigame(int successLevel)
    {
        Debug.Log($"🏋️ BenchPress finished. SuccessLevel = {successLevel}");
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

    public void advanceDay2()
    {
        Time.timeScale = 1;
        DayManager.currentDay++;
        DayManager.dayCount++;
        DayManager.dayLimit--;
        if (DayManager.currentDay > 6)
        {
            DayManager.currentDay = 0; 
        }
        DayManager.currentTraining = budiStats.budiSchedule.dailySchedules[DayManager.currentDay];
        Debug.Log(DayManager.currentTraining);
    }
}
