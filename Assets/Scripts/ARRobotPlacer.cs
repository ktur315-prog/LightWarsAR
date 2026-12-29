using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(ARRaycastManager))]
public class ARRobotPlacer : MonoBehaviour
{
    [Header("Assign your imported robot prefab here")]
    public GameObject robotPrefab;
    public ARPlaneManager planeManager;
    public Camera arCamera;
    public float spawnDistanceFallback = 1.5f;

    private ARRaycastManager raycaster;
    private static readonly List<ARRaycastHit> Hits = new();

    private void Awake()
    {
        raycaster = GetComponent<ARRaycastManager>();
        if (arCamera == null) arCamera = Camera.main;
    }

    private void Update()
    {
        if (robotPrefab == null || !TryGetTap(out Vector2 screenPosition)) return;

        if (raycaster.Raycast(screenPosition, Hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = Hits[0].pose;
            Instantiate(robotPrefab, pose.position, pose.rotation);
        }
    }

    private bool TryGetTap(out Vector2 position)
    {
        position = default;

        // New Input System (touchscreen)
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            position = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        // Editor testing with mouse
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            position = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }
}
