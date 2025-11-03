using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PinchToScale : MonoBehaviour
{
    public float scaleSpeed = 0.005f;

    public float minScale = 0.3f;

    public float maxScale = 3f;

    private float initialDistance;
    private Vector3 initialScale;
    private bool isScaling = false;

    private SelectableObjects selectable;

    void Start()
    {
        selectable = GetComponent<SelectableObjects>();
    }

    void Update()
    {
        if (selectable == null || !selectable.IsSelected)
            return;

        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Ýki parmak arasýndaki mesafeyi hesapla
            float currentDistance = Vector2.Distance(touch0.position, touch1.position);

            if (!isScaling)
            {
                // Ölçekleme baþlamadan önceki baþlangýç deðerleri
                initialDistance = currentDistance;
                initialScale = transform.localScale;
                isScaling = true;
            }
            else
            {
                // Ölçek farkýný hesapla
                float scaleFactor = (currentDistance / initialDistance);
                Vector3 newScale = initialScale * scaleFactor;

                // Ölçek aralýðýný sýnýrla
                newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
                newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);
                newScale.z = Mathf.Clamp(newScale.z, minScale, maxScale);

                transform.localScale = newScale;
            }
        }
        else
        {
            // Ýki parmak çekilince ölçekleme durur
            isScaling = false;
        }
    }
}
