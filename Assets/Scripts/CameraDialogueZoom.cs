using UnityEngine;

// Attach to the player's camera. PlayerInteractor calls BeginZoom()/EndZoom().
[RequireComponent(typeof(Camera))]
public class CameraDialogueZoom : MonoBehaviour
{
    public float normalFOV = 60f;
    public float zoomedFOV = 45f;
    public float zoomSpeed = 4f;

    private Camera cam;
    private bool zooming = false;

    void Start()
    {
        cam = GetComponent<Camera>();
        normalFOV = cam.fieldOfView;
    }

    public void BeginZoom() => zooming = true;
    public void EndZoom() => zooming = false;

    void Update()
    {
        float target = zooming ? zoomedFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, target, zoomSpeed * Time.deltaTime);
    }
}
