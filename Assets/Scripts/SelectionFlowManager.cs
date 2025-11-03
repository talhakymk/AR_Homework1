using System.Collections.Generic;
using UnityEngine;

public class SelectionFlowManager : MonoBehaviour
{
    public static SelectionFlowManager Instance { get; private set; }

    [Tooltip("Tüm selectable planet objeleri")]
    public List<PlanetInteraction> planets = new List<PlanetInteraction>();

    private PlanetInteraction currentSelected = null;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void OnPlanetFirstSelected(PlanetInteraction chosen)
    {
        if (currentSelected != null && currentSelected != chosen) return;

        currentSelected = chosen;

        // diðerlerini gizle
        foreach (var p in planets)
        {
            if (p != chosen)
                p.HideInstantOrSmooth();
        }
    }

    public void OnPlanetDeselected()
    {
        foreach (var p in planets)
        {
            p.Restore();
        }

        currentSelected = null;
    }

    public void OnCloseButtonPressed()
    {
        OnPlanetDeselected();
    }

    public PlanetInteraction GetCurrentSelected() => currentSelected;
}
