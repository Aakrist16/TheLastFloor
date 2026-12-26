
using UnityEngine;

public class DrawerInteraction : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public AudioSource drawerAudioSource;

    [Header("Settings")]
    public float interactDistance = 3f;
    public float openDistance = 0.3f;
    public float moveSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;

    void Start()
    {
        closedPosition = transform.localPosition;
        openPosition = closedPosition + new Vector3(0, 0, -openDistance);

        if (playerCamera == null)
        {
            Debug.LogError("Player Camera is not assigned!");
        }
    }

    void Update()
    {
        if (playerCamera == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                Debug.Log("Hit Object: " + hit.transform.name);

                if (hit.transform == transform)
                {
                    isOpen = !isOpen;

                    if (drawerAudioSource != null)
                    {
                        drawerAudioSource.Play();
                    }

                    Debug.Log(isOpen ? "Drawer Opened!" : "Drawer Closed!");
                }
            }
            else
            {
                Debug.Log("Nothing Hit!");
            }
        }

        Vector3 targetPosition = isOpen ? openPosition : closedPosition;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * moveSpeed
        );
    }
}
