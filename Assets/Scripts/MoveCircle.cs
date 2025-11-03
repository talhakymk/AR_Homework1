using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCircle : MonoBehaviour
{
    public float radius = 1.5f;       // daire yarýçapý
    public float rotationSpeed = 50f; // dönüþ hýzý
    public float driftTilt = 15f;     // drift açýsý (eðim efekti)

    private Vector3 centerPoint;
    private float angle = 0f;

    void Start()
    {
        // Araba ilk spawnlandýðýnda bulunduðu yer dairenin merkezi etrafýndaki ofset
        centerPoint = transform.position;
    }

    void Update()
    {
        // Dairenin etrafýnda dönen konumu hesapla
        angle += rotationSpeed * Time.deltaTime;
        float rad = angle * Mathf.Deg2Rad;

        // Pozisyonu daire üzerinde hareket ettir
        Vector3 offset = new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * radius;
        transform.position = centerPoint + offset;

        // Araba hareket yönüne doðru baksýn (drift efekti için küçük açýyla yan dönük)
        Vector3 direction = new Vector3(Mathf.Cos(rad), 0, -Mathf.Sin(rad));
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = targetRotation * Quaternion.Euler(0, driftTilt, 0);
    }
}
