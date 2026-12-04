using System.Collections;
using UnityEngine;

public class LedgeClimb : MonoBehaviour
{
    public float shimmySpeed = 1f;
    public float hangDistance = 0.35f;  // separación de la pared
    public float hangDrop = 1.8f;       // cuánto cuelga por debajo del borde
    public float climbDuration = 1.5f;  // dura lo mismo que la anim de subir
    [Header("IK manos")]
    public UnityEngine.Animations.Rigging.TwoBoneIKConstraint ikIzq, ikDer;
    public float handSpacing = 0.25f;   // separación de cada mano respecto al centro
    float ikWeight;
    float regrabBlockUntil;   // tiempo hasta el que no se puede volver a agarrar

    CharacterController controller;
    PlayerMovement movement;
    Animator animator;

    Transform izq, der;
    Vector3 wallNormal;  // apunta desde la pared hacia el personaje
    float t;             // 0 = extremo izq, 1 = extremo der
    bool hanging, climbing;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();
        animator = GetComponentInChildren<Animator>();
    }

    // 1. Detectar la cornisa
    void OnTriggerEnter(Collider other)
    {
        if (Time.time < regrabBlockUntil) return;
        if (hanging || climbing || controller.isGrounded) return;
        if (!other.CompareTag("Ledge")) return;

        izq = other.transform.Find("Extremo_Izq");
        der = other.transform.Find("Extremo_Der");

        // Punto del borde más cercano al personaje (0..1 en la línea)
        Vector3 line = der.position - izq.position;
        t = Mathf.Clamp01(Vector3.Dot(transform.position - izq.position, line) / line.sqrMagnitude);

        // Normal de la pared: perpendicular a la línea, hacia el personaje
        wallNormal = Vector3.Cross(line, Vector3.up).normalized;
        if (Vector3.Dot(wallNormal, transform.position - izq.position) < 0) wallNormal = -wallNormal;

        StartHang();
    }

    void StartHang()
    {
        hanging = true;
        movement.enabled = false;
        animator.SetBool("Hanging", true);
        transform.rotation = Quaternion.LookRotation(-wallNormal);
        SnapToLedge();
    }

    // 2. Colocar al personaje según t
    void SnapToLedge()
    {
        Vector3 edge = Vector3.Lerp(izq.position, der.position, t);
        Vector3 pos = edge + wallNormal * hangDistance + Vector3.down * hangDrop;
        controller.enabled = false;  // necesario para mover el transform a mano
        transform.position = pos;
        controller.enabled = true;
    }

    void Update()
    {
        if (!hanging) return;

        // 3. Shimmy
        float input = Input.GetAxisRaw("Horizontal");
        float length = Vector3.Distance(izq.position, der.position);
        // izquierda del personaje = hacia ExtremoIzq; si está al revés, cambia el signo
        float dir = Vector3.Dot(transform.right, (der.position - izq.position).normalized) > 0 ? input : -input;
        t = Mathf.Clamp01(t + dir * shimmySpeed * Time.deltaTime / length);
        bool atEnd = (t <= 0f && dir < 0) || (t >= 1f && dir > 0);
        animator.SetFloat("ShimmyDir", atEnd ? 0 : input, 0.1f, Time.deltaTime);
        SnapToLedge();

        // 4. Subir o soltarse
        if (Input.GetKeyDown(KeyCode.W) || Input.GetButtonDown("Jump"))
            StartCoroutine(ClimbUp());
        else if (Input.GetKeyDown(KeyCode.S))
            Drop();
    }
    void LateUpdate()
    {
        // Subir o bajar suavemente el peso del IK
        float targetWeight = hanging ? 1f : 0f;
        ikWeight = Mathf.MoveTowards(ikWeight, targetWeight, 4f * Time.deltaTime);
        ikIzq.weight = ikWeight;
        ikDer.weight = ikWeight;
        if (!hanging) return;

        // Colocar cada target sobre el borde, a cada lado del personaje
        Vector3 edge = Vector3.Lerp(izq.position, der.position, t);
        Vector3 lado = transform.right * handSpacing;
        ikIzq.data.target.position = edge - lado;
        ikDer.data.target.position = edge + lado;
    }

    IEnumerator ClimbUp()
    {
        hanging = false;
        climbing = true;
        animator.SetTrigger("ClimbUp");
        animator.SetBool("Hanging", false);
        controller.enabled = false;

        Vector3 edge = Vector3.Lerp(izq.position, der.position, t);
        Vector3 start = transform.position;
        Vector3 mid = new Vector3(start.x, edge.y + 0.05f, start.z);   // a la altura del borde
        Vector3 end = edge - wallNormal * 0.5f + Vector3.up * 0.05f;   // encima, ya dentro

        float elapsed = 0f;
        while (elapsed < climbDuration)
        {
            elapsed += Time.deltaTime;
            float p = elapsed / climbDuration;    // progreso de 0 a 1
            if (p < 0.6f)
                transform.position = Vector3.Lerp(start, mid, Mathf.SmoothStep(0, 1, p / 0.6f));
            else
                transform.position = Vector3.Lerp(mid, end, Mathf.SmoothStep(0, 1, (p - 0.6f) / 0.4f));
            yield return null;   // espera al siguiente frame
        }

        regrabBlockUntil = Time.time + 0.5f;
        controller.enabled = true;
        climbing = false;
        movement.enabled = true;
    }

    void Drop()
    {
        hanging = false;
        animator.SetBool("Hanging", false);
        controller.enabled = false;
        transform.position += wallNormal * 0.3f;  // separarlo para no volver a agarrarse al instante
        controller.enabled = true;
        movement.enabled = true;
    }
}