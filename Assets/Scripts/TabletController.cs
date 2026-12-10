using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class TabletController : MonoBehaviour
{
    [SerializeField] Rig rigTablet;        // Rig_Tablet
    [SerializeField] GameObject tablet;    // el cubo Tablet
    [SerializeField] float velocidad = 4f; // rapidez de la transición

    bool usandoTablet = false;

    void Start()
    {
        rigTablet.weight = 0f;
        tablet.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            usandoTablet = !usandoTablet;
            if (usandoTablet) tablet.SetActive(true);
        }

        float objetivo = usandoTablet ? 1f : 0f;
        rigTablet.weight = Mathf.MoveTowards(rigTablet.weight, objetivo, velocidad * Time.deltaTime);

        if (!usandoTablet && rigTablet.weight == 0f)
            tablet.SetActive(false);
    }
}