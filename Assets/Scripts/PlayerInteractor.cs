using UnityEngine;
using UnityEngine.UI;

// Attach to the player (or the player's camera). Casts a short ray forward
// each frame; if it hits something with a DialogueLine, the reticle's inner
// dot fades/scales in to indicate you can interact, and pressing E starts
// the conversation via the shared DialogueBox. Player movement is locked
// and the camera smoothly pans to the NPC's head level for the full
// duration of any conversation, including the choice screen.
public class PlayerInteractor : MonoBehaviour
{
    [Header("Refs")]
    public Transform rayOrigin;
    public DialogueBox dialogueBox;
    public AudioSource voiceSource;
    public CameraDialogueZoom cameraZoom;
    public PlayerController playerController;

    [Header("Reticle")]
    public Image reticleInner;
    public float reticleFadeSpeed = 8f;
    public float reticleActiveScale = 1f;
    public float reticleIdleScale = 0.5f;

    [Header("Tuning")]
    public float interactRange = 4f;
    public LayerMask interactMask = ~0;
    public float charsPerSecond = 35f;
    public float cameraPanSpeed = 3f;

    private DialogueLine currentTarget;
    private NpcFacePlayer currentFacer;
    private DialogueChoiceMenu currentChoiceMenu;
    private bool inConversation = false;

    void Update()
    {
        if (inConversation)
        {
            TrackNpcHead();
            return;
        }

        DialogueLine hitLine = null;
        NpcFacePlayer hitFacer = null;

        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out RaycastHit hit, interactRange, interactMask))
        {
            hitLine = hit.collider.GetComponent<DialogueLine>();
            hitFacer = hit.collider.GetComponent<NpcFacePlayer>();
        }

        currentTarget = hitLine;
        currentFacer = hitFacer;

        UpdateReticle(currentTarget != null);

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            StartConversation();
        }
    }

    void TrackNpcHead()
    {
        if (currentFacer == null || currentFacer.headTarget == null || rayOrigin == null) return;

        Vector3 direction = currentFacer.headTarget.position - rayOrigin.position;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        rayOrigin.rotation = Quaternion.Slerp(rayOrigin.rotation, targetRotation, cameraPanSpeed * Time.deltaTime);
    }

    void UpdateReticle(bool targetFound)
    {
        if (reticleInner == null) return;

        float targetAlpha = targetFound ? 1f : 0f;
        float targetScale = targetFound ? reticleActiveScale : reticleIdleScale;

        Color c = reticleInner.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, reticleFadeSpeed * Time.deltaTime);
        reticleInner.color = c;

        float currentScale = reticleInner.transform.localScale.x;
        float newScale = Mathf.Lerp(currentScale, targetScale, reticleFadeSpeed * Time.deltaTime);
        reticleInner.transform.localScale = new Vector3(newScale, newScale, 1f);
    }

    void StartConversation()
    {
        inConversation = true;

        if (playerController != null) playerController.enabled = false;
        currentFacer?.BeginLookAt(rayOrigin);
        cameraZoom?.BeginZoom();

        currentChoiceMenu = currentTarget.GetComponent<DialogueChoiceMenu>();
        if (currentChoiceMenu != null)
        {
            currentChoiceMenu.BeginConversation(OnLineShown);
        }
        else
        {
            StartCoroutine(dialogueBox.TypeLineRoutine(currentTarget.GetLine(), charsPerSecond));
            OnLineShown();
        }
    }

    void OnLineShown()
    {
        var clip = currentTarget.GetAudio();
        if (clip != null && voiceSource != null)
        {
            voiceSource.Stop();
            voiceSource.clip = clip;
            voiceSource.Play();
        }

        var vp = currentTarget.GetComponent<VariancePoint>();
        if (vp != null)
            GameManager.Instance?.MarkNoticed(vp.variancePointId);

        CancelInvoke(nameof(EndConversation));
        Invoke(nameof(EndConversation), 4.5f);
    }

    void EndConversation()
    {
        inConversation = false;
        if (playerController != null) playerController.enabled = true;
        currentFacer?.EndLookAt();
        cameraZoom?.EndZoom();
        dialogueBox?.Hide();
    }
}