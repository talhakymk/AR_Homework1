using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveRandom : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistance = 5f;   // Ýleri gideceði mesafe
    public float moveSpeed = 2f;      // Hareket hýzý
    public float turnDuration = 2f;   // Dönüþ süresi (sn cinsinden)
    public float driftIntensity = 0.5f; // Dönüþte yana kayma miktarý

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool goingForward = true;
    private bool isTurning = false;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + transform.forward * moveDistance;
    }

    void Update()
    {
        if (!isTurning)
        {
            MoveBetweenPoints();
        }
    }

    void MoveBetweenPoints()
    {
        Vector3 target = goingForward ? targetPos : startPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            StartCoroutine(DriftTurn());
        }
    }

    IEnumerator DriftTurn()
    {
        isTurning = true;

        // Dönüþ süresi boyunca 180 derece yumuþak dönüþ yap
        float elapsed = 0f;
        Quaternion startRot = transform.rotation;
        Quaternion endRot = Quaternion.Euler(0, transform.eulerAngles.y + 180f, 0);

        // Dönüþ sýrasýnda yanal kayma (drift) için yön belirle
        float driftDir = goingForward ? 1f : -1f;

        while (elapsed < turnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / turnDuration);

            // Rotasyonu yumuþak þekilde deðiþtir
            transform.rotation = Quaternion.Slerp(startRot, endRot, t);

            // Drift efekti: dönüþte yan kayma
            Vector3 driftOffset = transform.right * Mathf.Sin(t * Mathf.PI) * driftIntensity * driftDir;
            transform.position += driftOffset * Time.deltaTime;

            yield return null;
        }

        goingForward = !goingForward;
        isTurning = false;
    }
}
