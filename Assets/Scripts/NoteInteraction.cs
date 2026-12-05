
using UnityEngine;
using TMPro;

public class NoteInteraction : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public GameObject notePanel;
    public TMP_Text noteContent;
    public TMP_Text worldNoteText;

    [Header("Settings")]
    public float interactDistance = 5f;

    [TextArea(5, 10)]
    public string noteMessage = "None of this is real.\nEverything you see here is fake.\nGet out of this place, and do it quickly.";

    private bool isReading = false;

    void Start()
    {
        notePanel.SetActive(false);
        UpdateNoteText();
    }

    void Update()
    {
        if (playerCamera == null || notePanel == null)
            return;

        if (Input.GetMouseButtonDown(0) && !isReading)
        {
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                if (hit.transform == transform)
                {
                    OpenNote();
                }
            }
        }

        if (isReading && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseNote();
        }
    }

    void UpdateNoteText()
    {
        if (noteContent != null)
            noteContent.text = noteMessage;

        if (worldNoteText != null)
            worldNoteText.text = noteMessage;
    }

    void OpenNote()
    {
        isReading = true;
        UpdateNoteText();

        notePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    void CloseNote()
    {
        isReading = false;
        notePanel.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
