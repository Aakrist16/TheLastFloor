
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public Transform door;
    public GameObject doorMessage;
    public AudioSource doorAudioSource;

    [Header("Door Settings")]
    public bool requiresKey = true;
    public float interactDistance = 3f;
    public float openSpeed = 3f;

    [Header("Opening Rotation Coordinates")]
    public Vector3 openRotationCoordinates = new Vector3(0, -90, 0);

    [Header("Position Settings")]
    public bool usePositionOffset = false;
    public Vector3 openPosition = Vector3.zero;

    private bool isOpen = false;
    private float messageTimer = 0f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Vector3 closedPosition;

    void Start()
    {
        closedRotation = transform.localRotation;

        openRotation = Quaternion.Euler(openRotationCoordinates);

        if (door != null)
            closedPosition = door.localPosition;

        if (doorMessage != null)
            doorMessage.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            CheckInteraction();
        }

        if (messageTimer > 0)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0 && doorMessage != null)
                doorMessage.SetActive(false);
        }

        Quaternion targetRotation = isOpen
            ? openRotation
            : closedRotation;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );

        if (usePositionOffset && door != null)
        {
            Vector3 targetPosition = isOpen
                ? openPosition
                : closedPosition;

            door.localPosition = Vector3.Lerp(
                door.localPosition,
                targetPosition,
                Time.deltaTime * openSpeed
            );
        }
    }

    void CheckInteraction()
    {
        if (playerCamera == null || door == null)
            return;

        Ray ray = new Ray(
            playerCamera.position,
            playerCamera.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (hit.transform == door ||
                hit.transform.IsChildOf(door))
            {
                if (requiresKey && !PlayerKey.hasKey)
                {
                    if (doorMessage != null)
                    {
                        doorMessage.SetActive(true);
                        messageTimer = 2.5f;
                    }

                    Debug.Log("This door is locked. I need a key.");
                    return;
                }

                if (doorMessage != null)
                    doorMessage.SetActive(false);

                isOpen = !isOpen;

                if (doorAudioSource != null)
                    doorAudioSource.Play();

                Debug.Log(isOpen ? "Door Opened!" : "Door Closed!");
            }
        }
    }
}
