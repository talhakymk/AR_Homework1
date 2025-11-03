using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class ContentPlacer : MonoBehaviour
{
    public GameObject stationaryObject;
    public Transform anchorstage;

    private GameObject currentObject;

    public void PlaceAtHit(HitTestResult result)
    {
        if (stationaryObject == null)
        {
            return;
        }

        if (currentObject != null)
        {
            Destroy(currentObject);
        } 

       currentObject = Instantiate(stationaryObject, result.Position, result.Rotation);

        if(anchorstage != null)
        {
            currentObject.transform.SetParent(anchorstage, worldPositionStays: true);
        }
    }

    public void PlaceAtPosition(Vector3 pos, Quaternion rot)
    {
        if (stationaryObject == null)
        {
            return;
        }
        GameObject go = Instantiate(stationaryObject, pos, rot);
        if (anchorstage != null)
        {
            go.transform.SetParent(anchorstage, worldPositionStays: true);
        }
    }

    public void PlaceDefault()
    {
        if (stationaryObject == null)
        {
            return;
        }
        GameObject go = Instantiate(stationaryObject, anchorstage != null ? anchorstage.position : Vector3.zero, Quaternion.identity);
        if (anchorstage != null)
        {
            go.transform.SetParent(anchorstage, worldPositionStays: true);
        }
    }
}
