using UnityEngine;
using System.Collections;
using TMPro;

public class ClientSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject clientPrefab;
    public Transform spawnPoint;

    [Header("UI Notification")]
    public GameObject notificationPanel;
    private TextMeshProUGUI notificationTMP;

    private bool hasSpawnedClient = false;

    private void Start()
    {
        // Cari TMP pada notifikasi
        if (notificationPanel != null)
            notificationTMP = notificationPanel.GetComponentInChildren<TextMeshProUGUI>();

        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }


    IEnumerator ShowNotification(string msg)
    {
        if (notificationPanel == null)
        {
            Debug.Log("[Notif] " + msg);
            yield break;
        }

        notificationTMP.text = msg;
        notificationPanel.SetActive(true);

        yield return new WaitForSeconds(3f);

        notificationPanel.SetActive(false);
    }
}
