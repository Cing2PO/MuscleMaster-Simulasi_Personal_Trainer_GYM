using UnityEngine;

[CreateAssetMenu(fileName = "ClientStats", menuName = "Clients/ClientStats")]
public class ClientStats : ScriptableObject
{
    public string ClientName;
    public string tujuan;
    public int Strength;
    public int Stamina;
    public int Flexibility;
    public int Control;
    public int Speed;
    public int Fatigue;
    public int dayLimit;
}
