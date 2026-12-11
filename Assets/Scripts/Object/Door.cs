using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class Door : Interactable
{
    [SerializeField] private Transform hinge;
    [SerializeField] private Vector3 hingeAxis = Vector3.up;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float duration = 1f;
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private Collider[] blockingColliders;

    private bool isOpen;

    public override bool CanInteract => !isOpen;

    private void Reset()
    {
        blockingColliders = GetComponentsInChildren<Collider>();

    }

    public override void Interact(PlayerController player)
    {
        if (isOpen) return;
        isOpen = true;

        foreach (Collider c in blockingColliders)
            if (c != null) c.enabled = false;

        StartCoroutine(OpenRoutine());
    }

    [ContextMenu("Test Open")]
    private void TestOpen() => Interact(null);

    private IEnumerator OpenRoutine()
    {
        Vector3 pivot = hinge != null ? hinge.position : transform.position;
        Vector3 axis = hingeAxis.normalized;
        float prevAngle = 0f;
        float t = 0f;

        while(t<1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            float angle = openAngle * ease.Evaluate(Mathf.Clamp01(t));
            transform.RotateAround(pivot, axis, angle - prevAngle);
            prevAngle = angle;
            yield return null;
        }

        transform.RotateAround(pivot, axis, openAngle - prevAngle);
       
    }
}
