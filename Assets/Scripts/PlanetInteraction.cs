using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlanetInteraction : MonoBehaviour
{
    [Header("References")]
    public GameObject infoText;

    [Header("UI Elements")]
    public GameObject closeButton;

    [Header("Scale settings")]
    public float focusScaleMultiplier = 1.5f;
    public float scaleDuration = 0.7f;

    [Header("Flash settings")]
    public float flashDuration = 1.2f;
    public Color flashColor = Color.white;

    private Vector3 originalScale;
    private int tapCount = 0;

    private Renderer[] renderers;
    private List<Material> mats = new List<Material>();
    private Color baseColor;
    private Color baseEmission;

    void OnEnable()
    {
        if (closeButton != null)
            closeButton.SetActive(false);

        originalScale = transform.localScale;

        if (infoText != null)
            infoText.SetActive(false);

        renderers = GetComponentsInChildren<Renderer>();
        mats.Clear();

        foreach (var r in renderers)
        {
            // SharedMaterial deðil Material kullan — böylece instance oluþturur.
            Material m = Instantiate(r.sharedMaterial); // sharedMaterial’dan clone al
            r.material = m; // objeye ata
            mats.Add(m);
        }

        // Ýlk materyali referans alarak renkleri belirle
        if (mats.Count > 0)
        {
            var mat = mats[0];

            if (mat.HasProperty("_Color"))
                baseColor = mat.color;
            else if (mat.HasProperty("_BaseColor"))
                baseColor = mat.GetColor("_BaseColor");
            else
                baseColor = Color.gray;

            if (mat.HasProperty("_EmissionColor"))
                baseEmission = mat.GetColor("_EmissionColor");
        }
    }

    public void OnSelectedByUser()
    {
        var manager = SelectionFlowManager.Instance;
        if (manager == null) return;

        var current = manager.GetCurrentSelected();

        if (current == null)
        {
            // FIRST TAP
            if (closeButton != null)
                closeButton.SetActive(true);

            tapCount = 1;
            manager.OnPlanetFirstSelected(this);
            StartCoroutine(SmoothScale(originalScale, originalScale * focusScaleMultiplier, scaleDuration));
        }
        else if (current == this)
        {
            tapCount++;

            if (tapCount == 2)
            {
                // SECOND TAP: show info text
                if (infoText != null)
                    infoText.SetActive(true);
            }
            else if (tapCount == 3)
            {
                // THIRD TAP: flash color
                StartCoroutine(FlashEffect());
            }
        }
    }

    public void HideInstantOrSmooth()
    {
        gameObject.SetActive(false);
    }

    public void Restore()
    {
        if (closeButton != null)
            closeButton.SetActive(false);

        gameObject.SetActive(true);
        StopAllCoroutines();
        transform.localScale = originalScale;
        tapCount = 0;

        if (infoText != null)
            infoText.SetActive(false);

        foreach (var m in mats)
        {
            if (m.HasProperty("_Color"))
                m.color = baseColor;
            if (m.HasProperty("_EmissionColor"))
                m.SetColor("_EmissionColor", baseEmission);
        }
    }

    IEnumerator SmoothScale(Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        transform.localScale = to;
    }

    IEnumerator FlashEffect()
    {
        foreach (var m in mats)
        {
            if (m.HasProperty("_Color"))
                baseColor = m.color;
            if (m.HasProperty("_EmissionColor"))
                baseEmission = m.GetColor("_EmissionColor");
        }

        if (mats == null || mats.Count == 0) yield break;

        float elapsed = 0f;
        float strongIntensity = 2.5f;
        float duration = flashDuration * 2f;

        Color[] colors = new Color[]
        {
            Color.white,
            new Color(0.4f, 0.8f, 1f), // açýk mavi
            new Color(1f, 0.3f, 0.7f)  // pembe
        };

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.PingPong(elapsed * 1.5f, 1f);
            Color targetColor = Color.Lerp(colors[0], colors[1], t);
            if (elapsed > duration / 2)
                targetColor = Color.Lerp(colors[1], colors[2], t);

            foreach (var m in mats)
            {
                if (m.HasProperty("_Color"))
                    m.color = targetColor;
                if (m.HasProperty("_EmissionColor"))
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", targetColor * strongIntensity);
                }
            }
            yield return null;
        }

        foreach (var m in mats)
        {
            if (m.HasProperty("_Color"))
                m.color = baseColor;
            if (m.HasProperty("_EmissionColor"))
                m.SetColor("_EmissionColor", baseEmission);
        }
    }
}
