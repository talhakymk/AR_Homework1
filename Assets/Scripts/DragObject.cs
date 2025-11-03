using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zCoord;

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);
        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit hit;

        switch (touch.phase)
        {
            case TouchPhase.Began:
                if (Physics.Raycast(ray, out hit) && hit.transform == transform)
                {
                    isDragging = true;
                    zCoord = Camera.main.WorldToScreenPoint(transform.position).z;
                    offset = transform.position - Camera.main.ScreenToWorldPoint(
                        new Vector3(touch.position.x, touch.position.y, zCoord)
                    );
                }
                break;

            case TouchPhase.Moved:
                if (isDragging)
                {
                    Vector3 newPos = Camera.main.ScreenToWorldPoint(
                        new Vector3(touch.position.x, touch.position.y, zCoord)
                    ) + offset;
                    transform.position = newPos;
                }
                break;

            case TouchPhase.Ended:
                isDragging = false;
                break;
        }
    }
}
