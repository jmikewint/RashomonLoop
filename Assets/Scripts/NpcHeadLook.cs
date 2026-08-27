using UnityEngine;

// Requires "IK Pass" enabled on the base layer of this character's Animator
// Controller (Animator window -> Layers tab -> gear icon on Base Layer ->
// check IK Pass). Without that, OnAnimatorIK never fires.
[RequireComponent(typeof(Animator))]
public class NpcHeadLook : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public Transform headLookTarget; // ideally the player's camera/eye transform for a natural look height

    [Header("Proximity activation (while walking toward the player)")]
    public float activationDistance = 6f;

    [Header("Feel")]
    [Range(0f, 1f)] public float maxLookWeight = 0.7f; // keep some subtlety, not a robotic full snap
    public float weightSmoothSpeed = 3f;

    [Header("Facing check - prevents staring when player is behind her")]
    [Range(-1f, 1f)] public float facingDotThreshold = 0f; // 0 = player must be within a 90-degree cone in front

    private Animator animator;
    private float currentWeight = 0f;
    private bool forceActive = false; // set true once she arrives, to keep staring regardless of distance

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Call this once she reaches her destination, so she keeps looking at
    // the player while awaiting interaction rather than only within range.
    public void SetForceActive(bool value)
    {
        forceActive = value;
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        float facingDot = Vector3.Dot(transform.forward, toPlayer.normalized);
        bool isInFront = facingDot >= facingDotThreshold;

        bool shouldLook = (forceActive || distance <= activationDistance) && isInFront;

        float targetWeight = shouldLook ? maxLookWeight : 0f;
        currentWeight = Mathf.Lerp(currentWeight, targetWeight, weightSmoothSpeed * Time.deltaTime);

        animator.SetLookAtWeight(currentWeight, 0.3f, 0.8f, 1f, 0.5f);

        Vector3 targetPos = headLookTarget != null ? headLookTarget.position : player.position + Vector3.up * 1.6f;
        animator.SetLookAtPosition(targetPos);
    }
}