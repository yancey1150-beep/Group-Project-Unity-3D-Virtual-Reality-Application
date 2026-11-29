using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class AimLauncher : MonoBehaviour
{
    [Header("Aim Settings")]
    public Camera mainCamera;
    public float previewLength = 4f;
    public LayerMask floorLayer = ~0;

    private LineRenderer lineRenderer;
    private Transform targetBall;
    private Vector3 aimDirection = Vector3.forward;
    private bool isAiming;

    public event Action<Vector3> OnLaunchConfirmed;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        if (mainCamera == null) mainCamera = Camera.main;
    }

    public void BeginAim(Transform ballTransform)
    {
        targetBall = ballTransform;
        isAiming = true;
        lineRenderer.enabled = true;
    }

    public void CancelAim()
    {
        isAiming = false;
        lineRenderer.enabled = false;
    }

    private void Update()
    {
        if (!isAiming || targetBall == null || Mouse.current == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane arenaPlane = new Plane(Vector3.up, targetBall.position);

        if (arenaPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 dir = hitPoint - targetBall.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.01f)
                aimDirection = dir.normalized;
        }

        Vector3 startPos = targetBall.position;
        Vector3 endPos = startPos + aimDirection * previewLength;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CancelAim();
            OnLaunchConfirmed?.Invoke(aimDirection);
        }
    }
}
