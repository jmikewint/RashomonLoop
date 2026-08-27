using UnityEngine;

// Attach to any rigged, animated NPC (like Mara) that needs to walk a fixed
// path during a witness pass, then stop. Drag ordered waypoint Transforms
// into the "waypoints" array - empty GameObjects placed in the scene work fine.
public class NpcWaypointWalker : MonoBehaviour
{
    public Transform[] waypoints;
    public float moveSpeed = 1.5f;
    public float rotationSpeed = 5f;
    public float arrivalThreshold = 0.15f;

    private int currentIndex = 0;
    private Animator animator;
    private bool finished = false;

    public bool IsFinished => finished;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (finished || waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < arrivalThreshold)
        {
            currentIndex++;
            if (currentIndex >= waypoints.Length)
            {
                finished = true;
                animator?.SetBool("IsWalking", false);
                return;
            }
        }
        else
        {
            animator?.SetBool("IsWalking", true);

            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);

            // Move in the direction the character is actually FACING right now,
            // not straight toward the target - avoids sliding sideways while
            // still rotating to catch up with a new waypoint direction.
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }
}