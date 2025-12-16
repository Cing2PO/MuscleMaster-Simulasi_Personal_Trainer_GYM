using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "TrainingStatsGain", menuName = "Scriptable Objects/TrainingStatsGain")]
public class TrainingData : ScriptableObject
{
    public string nama;
    public string description;
    public int STRgain;
    public int STMgain;
    public int FLXgain;
    public int CONgain;
    public int SPDgain;
    public int FTGgain;
    public Image image;
    public Sprite ilustrasi;
}
