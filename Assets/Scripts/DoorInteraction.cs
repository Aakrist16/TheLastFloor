
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public Transform playerCamera;
    public Transform door;

    public float interactDistance = 3f;
    public float openSpeed = 0.5f;

    private bool isOpen = false;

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
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            CheckInteraction();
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
        float distance = Vector3.Distance(
            playerCamera.position,
            door.position
        );

        Debug.Log("Player to Door Distance: " + distance);
        Debug.Log("Interaction Range: " + interactDistance);

        Ray ray = new Ray(
            playerCamera.position,
            playerCamera.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Debug.Log("Hit Object: " + hit.transform.name);

            if (hit.transform == door ||
                hit.transform.IsChildOf(door))
            {
                isOpen = !isOpen;
                Debug.Log(isOpen ? "Door Opened!" : "Door Closed!");
            }
        }
        else
        {
            Debug.Log("Nothing Hit");
        }
    }

}
