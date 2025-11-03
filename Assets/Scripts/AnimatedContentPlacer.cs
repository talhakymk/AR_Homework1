using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class AnimatedContentPlacer : MonoBehaviour
{
    public GameObject animatedPrefab1;
    public GameObject animatedPrefab2;
    public AnchorBehaviour anchorStage;

    private List<GameObject> placedObjects = new List<GameObject>();
    private int clickCount = 0;
    private const int maxObjects = 2;

    public void PlaceAtHit(HitTestResult result)
    {
        // Hangi prefab kullanýlacak?
        GameObject prefabToPlace = (clickCount % 2 == 0) ? animatedPrefab1 : animatedPrefab2;
        clickCount++;

        // Yeni objeyi oluþtur
        GameObject newObject = Instantiate(prefabToPlace, result.Position, result.Rotation);

        // AnchorStage'e baðla
        if (anchorStage != null)
        {
            newObject.transform.SetParent(anchorStage.transform, worldPositionStays: true);
        }

        // Listeye ekle
        placedObjects.Add(newObject);

        // Eðer 2'den fazla obje varsa en eskisini sil
        if (placedObjects.Count > maxObjects)
        {
            Destroy(placedObjects[0]);
            placedObjects.RemoveAt(0);
        }
    }
}
