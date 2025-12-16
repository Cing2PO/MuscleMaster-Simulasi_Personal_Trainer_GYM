using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private float rayRadius = 0.35f;
    [SerializeField] private LayerMask interactLayer;
    private Camera playerCamera;

    [Header("UI Elements")]
    [SerializeField] private GameObject interactPanel;

    private MonoBehaviour currentTarget;
    private bool canInteract = false;

    private void Awake()
    {
        playerCamera = Camera.main;
    }

    private void Start()
    {
        if (interactPanel != null)
            interactPanel.SetActive(false);
    }

    private void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        // SphereCast → lebih mudah mendeteksi target
        bool hitSomething = Physics.SphereCast(
            ray,
            rayRadius,
            out hit,
            interactRange,
            interactLayer,
            QueryTriggerInteraction.Collide
        );

        if (!hitSomething)
        {
            HideInteractUI();
            return;
        }

        // Ambil semua tipe interaksi
        EquipmentInteract equipment = hit.collider.GetComponent<EquipmentInteract>();
        ComputerInteract computer = hit.collider.GetComponent<ComputerInteract>();
        ClientInteract client = hit.collider.GetComponent<ClientInteract>();

        if (equipment != null)
        {
            currentTarget = equipment;
            interactPanel.SetActive(true);
            canInteract = true;
        }
        else if (computer != null)
        {
            currentTarget = computer;
            interactPanel.SetActive(true);
            canInteract = true;
        }
        else if (client != null)
        {
            currentTarget = client;
            interactPanel.SetActive(true);
            canInteract = true;
        }
        else
        {
            HideInteractUI();
            return;
        }

        // Tekan E untuk interaksi
        if (Input.GetKeyDown(KeyCode.E))
            OnInteractButtonPressed();
    }

   

    private void HideInteractUI()
    {
        if (!interactPanel.activeSelf) return;

        interactPanel.SetActive(false);
        currentTarget = null;
        canInteract = false;
    }

    private void OnInteractButtonPressed()
    {
        Debug.Log("Interact button pressed.");
        if (!canInteract || currentTarget == null) return;

        if (currentTarget is EquipmentInteract eq)
            eq.Interact();
        else if (currentTarget is ComputerInteract pc)
            pc.Interact();
        else if (currentTarget is ClientInteract client)
            client.Interact();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactRange);
        Gizmos.DrawWireSphere(playerCamera.transform.position + playerCamera.transform.forward * interactRange, rayRadius);
    }
#endif
}
