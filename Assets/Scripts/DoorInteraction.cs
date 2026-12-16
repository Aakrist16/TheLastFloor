
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public Transform playerCamera;
    public Transform door;
    public GameObject doorMessage;

    public float interactDistance = 3f;
    public float openSpeed = 0.5f;

    private bool isOpen = false;
    private float messageTimer = 0f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(0, 90, 0);

        closedPosition = door.localPosition;
        openPosition = new Vector3(0, 0.37f, 4.31f);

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

        if (isOpen)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                openRotation,
                Time.deltaTime * openSpeed
            );

            door.localPosition = Vector3.Lerp(
                door.localPosition,
                openPosition,
                Time.deltaTime * openSpeed
            );
        }
        else
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                closedRotation,
                Time.deltaTime * openSpeed
            );

            door.localPosition = Vector3.Lerp(
                door.localPosition,
                closedPosition,
                Time.deltaTime * openSpeed
            );
        }
    }

    void CheckInteraction()
    {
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
                if (!PlayerKey.hasKey)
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
                Debug.Log(isOpen ? "Door Opened!" : "Door Closed!");
            }
        }
    }
}
