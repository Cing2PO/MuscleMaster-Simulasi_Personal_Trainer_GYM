using UnityEngine;

public class ClientInteract : MonoBehaviour
{

    [Header("UI Target")]
    public GameObject trainingUI;   // panel UI latihan

    private ClientAI aiComponent;
    private bool isUIOpen = false;

    private void Start()
    {
        aiComponent = GetComponent<ClientAI>();
    }

    public void Interact()
    {
        if (trainingUI == null)
        {
            Debug.LogWarning("Training UI not assigned!");
            return;
        }

        // toggle UI
        isUIOpen = !isUIOpen;
        trainingUI.SetActive(isUIOpen);

        // atur cursor dan waktu agar terasa seperti menu
        Cursor.lockState = isUIOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isUIOpen;

        Time.timeScale = isUIOpen ? 0 : 1; // pause game ketika UI terbuka

        Debug.Log(isUIOpen ? "Opened Client Management UI" : "Closed Client Management UI");
    }
}
