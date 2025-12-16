using UnityEngine;

public class ComputerInteract : MonoBehaviour
{
    [Header("UI Target")]
    public GameObject clientManagementUI; // panel UI manajemen klien

    private bool isUIOpen = false;

    public void Interact()
    {
        if (clientManagementUI == null)
        {
            Debug.LogWarning("Client Management UI not assigned!");
            return;
        }

        // toggle UI
        isUIOpen = !isUIOpen;
        clientManagementUI.SetActive(isUIOpen);

        // atur cursor dan waktu agar terasa seperti menu
        Cursor.lockState = isUIOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isUIOpen;

        //Time.timeScale = isUIOpen ? 0 : 1; // pause game ketika UI terbuka

        Debug.Log(isUIOpen ? "Opened Client Management UI" : "Closed Client Management UI");
    }
}
