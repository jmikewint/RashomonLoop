using UnityEngine;
using UnityEngine.UI;

// Attach to the player (or the player's camera). Casts a short ray forward each frame;
// if it hits something with a DialogueLine, shows a prompt and lets you press E to read it.
public class PlayerInteractor : MonoBehaviour
{
    [Header("Refs")]
    public Transform rayOrigin; // usually your player camera
    public Text promptText;     // small "Press E to talk" UI label
    public Text dialogueText;   // the actual line display, shown on interact

    [Header("Tuning")]
    public float interactRange = 3f;
    public LayerMask interactMask = ~0; // default: everything

    private DialogueLine currentTarget;

    void Update()
    {
        DialogueLine hitLine = null;

        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, interactRange, interactMask))
        {
            hitLine = hit.collider.GetComponent<DialogueLine>();
        }

        currentTarget = hitLine;

        if (promptText != null)
            promptText.gameObject.SetActive(currentTarget != null);

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            ShowLine(currentTarget.GetLine());

            // Optional: also count reading dialogue as "noticing" if this NPC
            // is tied to a VariancePoint - grab the id off a VariancePoint on the same object.
            var vp = currentTarget.GetComponent<VariancePoint>();
            if (vp != null)
                GameManager.Instance?.MarkNoticed(vp.variancePointId);
        }
    }

    void ShowLine(string line)
    {
        if (dialogueText == null) return;
        dialogueText.gameObject.SetActive(true);
        dialogueText.text = line;
        CancelInvoke(nameof(HideLine));
        Invoke(nameof(HideLine), 4f); // auto-hide after 4 seconds
    }

    void HideLine()
    {
        if (dialogueText != null) dialogueText.gameObject.SetActive(false);
    }
}
