using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Salto y gravedad")]
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;

    CharacterController controller;
    Animator animator;
    Vector3 velocity;          // solo usamos la Y (vertical)
    Transform cam;

    void OnEnable() { velocity = Vector3.zero; }
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        cam = Camera.main.transform;
    }

    void Update()
    {
        bool grounded = controller.isGrounded;
        if(grounded) animator.ResetTrigger("Jump"); // lo pega al suelo

        // 1. Entrada relativa a la cámara
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

        // 2. Velocidad y giro
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        // 3. Salto
        if (grounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }

        // 4. Gravedad y movimiento final
        velocity.y += gravity * Time.deltaTime;
        controller.Move((move * speed + velocity) * Time.deltaTime);

        // 5. Parámetros del Animator
        animator.SetFloat("Speed", move.magnitude * speed, 0.1f, Time.deltaTime);
        animator.SetBool("Grounded", controller.isGrounded);
        animator.SetFloat("VerticalSpeed", velocity.y);
    }
}