using UnityEngine;
using UnityEngine.InputSystem;

public class TabletController : MonoBehaviour
{
    [SerializeField] GameObject tablet;   // el cubo Tablet
    Animator animator;
    bool usandoTablet = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        tablet.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            usandoTablet = !usandoTablet;
            animator.SetBool("Texting", usandoTablet);
            tablet.SetActive(usandoTablet);
        }
    }
}