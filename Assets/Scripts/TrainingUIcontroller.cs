using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TrainingUIcontroller : MonoBehaviour
{
    public TextMeshProUGUI namaTraining;
    public TextMeshProUGUI deskripsiTraining;
    public Image image;
    public TrainingData[] trainingDatas;
    public int currentIndex;
    public string currentTraining;  
    private void Update()
    {
        currentTraining = DayManager.currentTraining;
        trainingSwitch();
        updateText(currentIndex);
    }

    void updateText(int index)
    {
        image.sprite = trainingDatas[index].ilustrasi;
        namaTraining.text = currentTraining;
        deskripsiTraining.text = trainingDatas[index].description + "\n" +
        "Strenght gain:" + trainingDatas[index].STRgain + "\n" +
        "Stamina gain: " + trainingDatas[index].STMgain + "\n" +
        "Flexibility gain: " + trainingDatas[index].FLXgain + "\n" +
        "Control gain: " + trainingDatas[index].CONgain + "\n" +
        "Speed gain: " + trainingDatas[index].SPDgain + "\n" +
        "Fatigue gain: " + trainingDatas[index].FTGgain;
    }

    void trainingSwitch()
    {
        if(currentTraining == "BenchPress")
        {
            currentIndex = 0;
        }
        else if(currentTraining == "AirSquat")
        {
            currentIndex = 1;
        }
        else if (currentTraining == "Cycling")
        {
            currentIndex = 2;
        }
        else if(currentTraining == "Treadmill")
        {
            currentIndex = 3;
        }
        else if(currentTraining == "Crunch")
        {
            currentIndex = 4;
        }
        else if(currentTraining == "Rest"){
            currentIndex = 5;
        }
    }
    public void startTrainingScene()
    {
        Time.timeScale = 1;
        string trainingType = DayManager.currentTraining;
        SceneManager.LoadScene(trainingType);
    }
}
