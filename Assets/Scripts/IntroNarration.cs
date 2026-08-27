using UnityEngine;
using UnityEngine.UI;

// Put on a Canvas in MainScene (or a dedicated Intro scene loaded first).
// Shows narration text, optionally plays a narrator voice clip, then lets
// the player press any key to begin. Disables player movement until dismissed.
public class IntroNarration : MonoBehaviour
{
    [TextArea(3, 6)]
    public string introText = "Something happened here. A theft, a death, an accident - " +
                               "you decide. Three people were in the building that night. " +
                               "None of them are telling the whole truth.";

    public Text narrationText;
    public GameObject introPanel;
    public AudioSource narratorSource;
    public AudioClip narratorClip;
    public PlayerController playerController; // to disable/enable during intro

    private bool dismissed = false;

    void Start()
    {
        if (narrationText != null) narrationText.text = introText;
        if (introPanel != null) introPanel.SetActive(true);

        if (playerController != null) playerController.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (narratorSource != null && narratorClip != null)
        {
            narratorSource.clip = narratorClip;
            narratorSource.Play();
        }
    }

    void Update()
    {
        if (dismissed) return;

        if (Input.anyKeyDown)
        {
            Dismiss();
        }
    }

    void Dismiss()
    {
        dismissed = true;
        if (introPanel != null) introPanel.SetActive(false);
        if (playerController != null) playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
