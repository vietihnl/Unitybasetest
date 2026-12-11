using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    [Header("SET UP")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.6f, 0f);

    
    [SerializeField] private float startYawOffset = 0f;
    [SerializeField] private float startPitch = 12f;

    [SerializeField] private float distance = 3f;
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 60f;

    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private float minDistance = 0.8f;  

    private float yaw;
    private float pitch;
    private bool dragging;

    
    public Vector3 PlanarForward => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    public Vector3 PlanarRight => Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("FollowCamera: chưa gán Target!", this);
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y + startYawOffset;
        pitch = startPitch;
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                bool overUI = EventSystem.current != null
                              && EventSystem.current.IsPointerOverGameObject();
                dragging = !overUI;
            }
            if (mouse.leftButton.wasReleasedThisFrame)
                dragging = false;

            if (dragging)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * sensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
            }
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + offset;
        Vector3 backDir = -(rot * Vector3.forward);

        
        float dist = distance;
        if (Physics.SphereCast(pivot, collisionRadius, backDir, out RaycastHit hit,
                               distance, ~0, QueryTriggerInteraction.Ignore))
        {
            dist = Mathf.Clamp(hit.distance, minDistance, distance);
        }

        transform.position = pivot + backDir * dist;
        transform.rotation = rot;
    }
}