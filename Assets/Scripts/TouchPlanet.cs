using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchPlanet : MonoBehaviour
{
    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TrySelectAt(Input.GetTouch(0).position);
        }
    }

    void TrySelectAt(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            var planet = hit.transform.GetComponent<PlanetInteraction>();
            if (planet != null)
            {
                planet.OnSelectedByUser();
            }
        }
    }
}
