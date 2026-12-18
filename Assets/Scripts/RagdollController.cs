using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class RagdollController : MonoBehaviour
{
    [SerializeField] Transform cadera;              
    [SerializeField] float duracionLevantarse = 2f;
    [SerializeField] float fuerzaCaida = 60f;
    [SerializeField] float tiempoParaRagdoll = 1f;  
    float tiempoCayendo = 0f;

    Rigidbody[] huesos;
    Collider[] collidersHuesos;
    Animator animator;
    CharacterController controller;
    PlayerMovement movimiento;
    RigBuilder rigBuilder;

    bool esRagdoll = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        movimiento = GetComponent<PlayerMovement>();
        rigBuilder = GetComponent<RigBuilder>();

        huesos = GetComponentsInChildren<Rigidbody>();
        collidersHuesos = new Collider[huesos.Length];
        for (int i = 0; i < huesos.Length; i++)
            collidersHuesos[i] = huesos[i].GetComponent<Collider>();

        ActivarRagdoll(false);
    }

    void Update()
    {
        
        bool controlNormal = !esRagdoll && movimiento.enabled && controller.enabled;
        if (controlNormal && !controller.isGrounded && controller.velocity.y < -0.1f)
            tiempoCayendo += Time.deltaTime;
        else
            tiempoCayendo = 0f;

       
        if (tiempoCayendo > tiempoParaRagdoll)
        {
            Vector3 velocidadCaida = controller.velocity;   
            ActivarRagdoll(true);
            foreach (Rigidbody rb in huesos) rb.linearVelocity = velocidadCaida;
            tiempoCayendo = 0f;
        }
        
        else if (Keyboard.current.rKey.wasPressedThisFrame && !esRagdoll)
        {
            ActivarRagdoll(true);
            cadera.GetComponent<Rigidbody>().AddForce(-transform.forward * fuerzaCaida, ForceMode.Impulse);
        }
        else if (Keyboard.current.fKey.wasPressedThisFrame && esRagdoll)
        {
            StartCoroutine(Levantarse());
        }
    }

    void ActivarRagdoll(bool activo)
    {
        esRagdoll = activo;

        foreach (Rigidbody rb in huesos) rb.isKinematic = !activo;
        foreach (Collider c in collidersHuesos) if (c) c.enabled = activo;

        animator.enabled = !activo;
        controller.enabled = !activo;
        movimiento.enabled = !activo;
        rigBuilder.enabled = !activo;
    }

    IEnumerator Levantarse()
    {
        Transform cabeza = animator.GetBoneTransform(HumanBodyBones.Head);
        Vector3 haciaPies = cadera.position - cabeza.position;
        haciaPies.y = 0f;

        foreach (Collider c in collidersHuesos) if (c) c.enabled = false;

        Vector3 posCadera = cadera.position;
        if (Physics.Raycast(posCadera + Vector3.up, Vector3.down, out RaycastHit hit, 5f))
            posCadera = hit.point;

        transform.position = posCadera;
        if (haciaPies.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(haciaPies);

        ActivarRagdoll(false);
        movimiento.enabled = false;
        animator.SetBool("Grounded", true);
        animator.SetFloat("VerticalSpeed", 0f);
        animator.Play("Getting Up", 0, 0f);

        yield return new WaitForSeconds(duracionLevantarse);
        movimiento.enabled = true;
    }
}