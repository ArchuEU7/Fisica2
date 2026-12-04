using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;                 // arrastra aquí al Player
    public Vector3 targetOffset = new Vector3(0, 1.6f, 0); // mira a la altura de la cabeza

    [Header("Distancia")]
    public float distance = 4f;
    public float minDistance = 1.5f;
    public float maxDistance = 8f;
    public float zoomSpeed = 2f;

    [Header("Rotación")]
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;            // cuánto puede mirar desde abajo
    public float maxPitch = 60f;             // cuánto puede mirar desde arriba
    public float startPitch = 20f;

    [Header("Suavizado y colisión")]
    public float followSmooth = 10f;
    public LayerMask collisionLayers = ~0;   // con qué choca la cámara
    public float collisionRadius = 0.25f;

    float yaw, pitch;
    Vector3 smoothPivot;

    void Start()
    {
        yaw = target.eulerAngles.y;
        pitch = startPitch;
        smoothPivot = target.position + targetOffset;
        Cursor.lockState = CursorLockMode.Locked;  // esconde el ratón (Esc para liberarlo)
    }

    void LateUpdate()
    {
        // 1. Ratón: girar alrededor del jugador
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 2. Rueda: zoom
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // 3. Punto que seguimos, suavizado
        Vector3 pivot = target.position + targetOffset;
        smoothPivot = Vector3.Lerp(smoothPivot, pivot, followSmooth * Time.deltaTime);

        // 4. Posición deseada: detrás del pivote según la rotación
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 dir = rot * Vector3.back;
        float finalDistance = distance;

        // 5. Colisión: si hay una pared entre jugador y cámara, acercarla
        if (Physics.SphereCast(smoothPivot, collisionRadius, dir, out RaycastHit hit,
                               distance, collisionLayers, QueryTriggerInteraction.Ignore))
            finalDistance = hit.distance;

        transform.position = smoothPivot + dir * finalDistance;
        transform.rotation = rot;
    }
}