using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Salto y gravedad")]
    public float alturaMaxima = 1.5f;
    public float alturaMinima = 0.5f;   
    public float gravity = -9.81f;

    CharacterController controller;
    Animator animator;
    Vector3 velocity;          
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
        if (grounded) animator.ResetTrigger("Jump");

       
        if (grounded && velocity.y < 0f) velocity.y = -2f;

        // Entrada relativa a la cámara
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

        // Velocidad y giro
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

       
        bool estadoPermiteSalto = animator.GetCurrentAnimatorStateInfo(0).IsName("Locomotion")
                                  && !animator.IsInTransition(0);

        if (grounded && estadoPermiteSalto && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(alturaMaxima * -2f * gravity);   // sale con fuerza de salto máximo
            animator.SetTrigger("Jump");
        }

        
        if (Input.GetButtonUp("Jump") && velocity.y > 0f)
        {
            float velocidadMinima = Mathf.Sqrt(alturaMinima * -2f * gravity);
            velocity.y = Mathf.Min(velocity.y, velocidadMinima);
        }

        //  Gravedad y movimiento final
        velocity.y += gravity * Time.deltaTime;
        controller.Move((move * speed + velocity) * Time.deltaTime);

        //  Parámetros del Animator
        animator.SetFloat("Speed", move.magnitude * speed, 0.1f, Time.deltaTime);
        animator.SetBool("Grounded", controller.isGrounded);
        animator.SetFloat("VerticalSpeed", velocity.y);
    }
}