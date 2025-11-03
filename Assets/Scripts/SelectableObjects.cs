using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectableObjects : MonoBehaviour
{
    public GameObject infoText;
    public bool rotateOnSelect = true;
    public float rotationSpeed = 50f;

    private bool isRotating = false;
    private static List<SelectableObjects> allSelectables = new List<SelectableObjects>();

    // Sadece seçili nesne true olacak
    public bool IsSelected { get; private set; } = false;

    void Awake()
    {
        allSelectables.Add(this);
    }

    void OnDestroy()
    {
        allSelectables.Remove(this);
    }

    void Start()
    {
        if (infoText != null)
            infoText.SetActive(false);
    }

    void Update()
    {
        // Text her zaman kameraya baksýn
        if (infoText != null && infoText.activeSelf)
        {
            infoText.transform.LookAt(Camera.main.transform);
            infoText.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);
        }

        // Eðer döndürme aktifse gezegen dönsün
        if (isRotating && rotateOnSelect)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    public void OnSelected()
    {
        // Diðer tüm gezegenleri kapat
        foreach (var obj in allSelectables)
        {
            if (obj.infoText != null)
                obj.infoText.SetActive(false);

            obj.isRotating = false;
            obj.IsSelected = false; // diðerlerini deselect et
        }

        // Bu gezegeni aktif et
        if (infoText != null)
            infoText.SetActive(true);

        isRotating = true;
        IsSelected = true;
    }
}
