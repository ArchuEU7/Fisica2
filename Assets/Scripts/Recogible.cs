using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Recogible : MonoBehaviour
{
    [SerializeField] Transform mano;              // mixamorig10:LeftHand
    [SerializeField] LayerMask capaRecogible;     // Recogible
    [SerializeField] float radio = 1.2f;
    [SerializeField] float momentoAgarre = 0.8f;  // segundo en que la mano toca el suelo
    [SerializeField] float duracionAnimacion = 2f;

    Animator animator;
    PlayerMovement movimiento;
    Rigidbody objetoEnMano;
    bool ocupado = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        movimiento = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame || ocupado) return;

        if (objetoEnMano != null) Soltar();
        else
        {
            Collider[] cerca = Physics.OverlapSphere(transform.position, radio, capaRecogible);
            if (cerca.Length > 0) StartCoroutine(Recoger(cerca[0].attachedRigidbody));
        }
    }

    IEnumerator Recoger(Rigidbody objeto)
    {
        ocupado = true;
        movimiento.enabled = false;
        animator.SetTrigger("PickUp");

        yield return new WaitForSeconds(momentoAgarre);
        objeto.isKinematic = true;
        objeto.GetComponent<Collider>().enabled = false;
        objeto.transform.SetParent(mano);
        objeto.transform.localPosition = Vector3.zero;
        objetoEnMano = objeto;

        yield return new WaitForSeconds(duracionAnimacion - momentoAgarre);
        movimiento.enabled = true;
        ocupado = false;
    }

    void Soltar()
    {
        objetoEnMano.transform.SetParent(null);
        objetoEnMano.GetComponent<Collider>().enabled = true;
        objetoEnMano.isKinematic = false;
        objetoEnMano = null;
    }
}