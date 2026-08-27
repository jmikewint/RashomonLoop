using UnityEngine;

// Attach alongside DialogueLine/VariancePoint/NpcHeadLook on every
// interactable NPC. Now purely a thin API - PlayerInteractor calls
// BeginLookAt()/EndLookAt() when a conversation starts/ends, and this
// forwards to the NPC's own NpcHeadLook so only the HEAD tracks the
// player (via Humanoid IK), never the whole body/root transform.
public class NpcFacePlayer : MonoBehaviour
{
    public Transform headTarget; // used by PlayerInteractor's camera-pan, unrelated to the IK head-look itself
    public NpcHeadLook headLook; // the actual head-only tracking, done via Animator IK

    public void BeginLookAt(Transform playerTransform)
    {
        headLook?.SetForceActive(true);
    }

    public void EndLookAt()
    {
        headLook?.SetForceActive(false);
    }
}