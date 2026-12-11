using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private float moveSpeed = 5f;
    private float jumpHeight = 1f;
    private float gravity = -20f;
    private float turnSpeed = 12f;
    [SerializeField] private Transform cam;
    [SerializeField] private Animator animator;

    private CharacterController cc;
    private PlayerControls controls;
    private Vector3 velocity;
    private bool isDead;
    private bool isLocked;
    public event System.Action Dead;

    public bool IsDead => isDead;
    public bool IsLocked => IsLocked;

    [SerializeField] private bool debugCollisions = false;
    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }
    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void Update()
    {
        if (isDead) {
            ApllyGravityOnly();
            return;
        }
        

        Vector2 input = isLocked? Vector2.zero : controls.Player.Move.ReadValue<Vector2>();

        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 dir = (fwd * input.y + right * input.x).normalized;

        if(dir.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (cc.isGrounded && velocity.y < 0) velocity.y = -2f;
        if(!isLocked && cc.isGrounded && controls.Player.Jump.WasPressedThisFrame())
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }
        velocity.y += gravity * Time.deltaTime;

        cc.Move((dir * moveSpeed + Vector3.up * velocity.y) * Time.deltaTime);

        animator.SetFloat("Speed", dir.magnitude);
        animator.SetBool("Grounded", cc.isGrounded);
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;
    }
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("Death");
        Dead?.Invoke();
    }    

    private void ApllyGravityOnly()
    {
        if (cc.isGrounded && velocity.y < 0f) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        cc.Move(Vector3.up * velocity.y * Time.deltaTime);
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (debugCollisions)
            Debug.Log($"Chạm: {hit.collider.name}", hit.collider);
    }
}
