using UnityEngine;

[ExecuteAlways]                      
[RequireComponent(typeof(BoxCollider))]
public class LedgeSetup : MonoBehaviour
{
    void Update()
    {
        if (Application.isPlaying) return;   

        BoxCollider box = GetComponent<BoxCollider>();
        Transform izq = transform.Find("Extremo_Izq");
        Transform der = transform.Find("Extremo_Der");
        if (izq == null || der == null) return;

       
        float halfX = box.size.x / 2f;
        float topY = box.center.y + box.size.y / 2f;

        izq.localPosition = new Vector3(box.center.x - halfX, topY, box.center.z);
        der.localPosition = new Vector3(box.center.x + halfX, topY, box.center.z);
    }
}