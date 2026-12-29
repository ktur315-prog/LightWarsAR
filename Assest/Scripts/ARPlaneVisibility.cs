using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARPlaneVisibility : MonoBehaviour
{
    public ARPlaneManager planeManager;
    public bool showDetectedPlanes = true;

    private void OnEnable()
    {
        if (planeManager != null)
            planeManager.planesChanged += OnPlanesChanged;
    }

    private void OnDisable()
    {
        if (planeManager != null)
            planeManager.planesChanged -= OnPlanesChanged;
    }

    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        foreach (var plane in args.added)
            SetPlaneVisible(plane);
        foreach (var plane in args.updated)
            SetPlaneVisible(plane);
    }

    private void SetPlaneVisible(ARPlane plane)
    {
        var renderer = plane.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.enabled = showDetectedPlanes;
    }
}
