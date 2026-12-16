
using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public Transform playerCamera;
    public GameObject keyMessage;

    public float interactDistance = 3f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(
                playerCamera.position,
                playerCamera.forward
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                if (hit.transform == transform ||
                    hit.transform.IsChildOf(transform))
                {
                    PlayerKey.hasKey = true;

                    if (keyMessage != null)
                    {
                        MessageAutoHide message =
                            keyMessage.GetComponent<MessageAutoHide>();

                        if (message != null)
                        {
                            message.ShowMessage(1.5f);
                        }
                    }

                    Debug.Log("Key Collected!");

                    Destroy(gameObject);
                }
            }
        }
    }
}
