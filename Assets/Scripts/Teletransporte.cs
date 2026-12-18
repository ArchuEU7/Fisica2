using UnityEngine;
using UnityEngine.InputSystem;

public class Teletransporte : MonoBehaviour
{
    [SerializeField] Transform destinoTorre;

    CharacterController controller;
    Vector3 posInicio;
    Quaternion rotInicio;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        posInicio = transform.position;
        rotInicio = transform.rotation;
    }

    void Update()
    {
        if (!controller.enabled) return;

        if (Keyboard.current.pKey.wasPressedThisFrame && destinoTorre != null)
            MoverA(destinoTorre.position, destinoTorre.rotation);
        else if (Keyboard.current.oKey.wasPressedThisFrame)
            MoverA(posInicio, rotInicio);
    }

    void MoverA(Vector3 posicion, Quaternion rotacion)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(posicion, rotacion);
        controller.enabled = true;
    }
}