using UnityEngine;
using System.Collections;

// Attach to a bell object. Player presses E while in range to ring it.
// Locks player movement, tracks the NPC with the player's own camera as
// they walk in via NpcWaypointWalker, locks her head-look on once she
// arrives, delivers a welcome line through the shared DialogueBox, then
// hands control back.
public class BellCutsceneTrigger : MonoBehaviour
{
    [Header("Refs")]
    public PlayerController playerController;
    public Transform playerCameraTransform;
    public NpcWaypointWalker npcWalker;
    public Transform npcHeadTarget;
    public NpcHeadLook npcHeadLook;

    [Header("Timing")]
    public float cutsceneDuration = 8f;
    public float trackingSpeed = 3f;

    [Header("Interaction")]
    public GameObject promptObject;

    [Header("Arrival greeting")]
    public DialogueBox dialogueBox;
    public AudioSource voiceSource;
    [TextArea(2, 4)]
    public string welcomeLine = "Oh! A guest. We don't get many out this way, not since... well. Come in, come in, don't mind the draft.";
    public AudioClip welcomeAudio;
    public float charsPerSecond = 35f;

    private bool triggered = false;
    private bool playerInRange = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        if (promptObject != null) promptObject.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (promptObject != null) promptObject.SetActive(false);
    }

    void Update()
    {
        if (triggered || !playerInRange) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            triggered = true;
            if (promptObject != null) promptObject.SetActive(false);
            StartCoroutine(RunCutscene());
        }
    }

    IEnumerator RunCutscene()
    {
        if (playerController != null) playerController.enabled = false;
        if (npcWalker != null) npcWalker.enabled = true;

        float elapsed = 0f;
        while (elapsed < cutsceneDuration)
        {
            if (playerCameraTransform != null && npcHeadTarget != null)
            {
                Vector3 direction = npcHeadTarget.position - playerCameraTransform.position;
                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    playerCameraTransform.rotation = Quaternion.Slerp(
                        playerCameraTransform.rotation, targetRotation, trackingSpeed * Time.deltaTime);
                }
            }

            if (npcWalker != null && npcWalker.IsFinished)
            {
                npcHeadLook?.SetForceActive(true);
                break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        if (dialogueBox != null)
        {
            if (voiceSource != null && welcomeAudio != null)
            {
                voiceSource.Stop();
                voiceSource.clip = welcomeAudio;
                voiceSource.Play();
            }

            yield return StartCoroutine(dialogueBox.TypeLineRoutine(welcomeLine, charsPerSecond));
            yield return new WaitForSeconds(2.5f);
            dialogueBox.Hide();
        }

        if (playerController != null) playerController.enabled = true;
    }
}