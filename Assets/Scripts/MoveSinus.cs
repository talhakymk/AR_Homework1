using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObject : MonoBehaviour
{
    public float speed = 1f;
    public float range = 0.2f;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Yukarý-aþaðý sinüs hareketi
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * speed) * range;
    }
}
