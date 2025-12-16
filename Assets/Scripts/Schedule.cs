using UnityEngine;

[CreateAssetMenu(fileName = "Schedule", menuName = "Clients/Schedule")]
public class Schedule : ScriptableObject
{
        public string[] dailySchedules = new string[7];
}
