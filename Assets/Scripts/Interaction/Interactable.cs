using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    private static readonly List<Interactable> all = new List<Interactable>();
    public static IReadOnlyList<Interactable> All => all;

    [Header("Tương tác")]
    [SerializeField] private float interactRadius = 1.2f;   // tính từ mép vật thể
    [SerializeField] private Transform iconAnchor;          // tùy chọn: để trống thì tự tính

    private Bounds cachedBounds;
    private bool hasBounds;

    public float InteractRadius => interactRadius;
    public virtual bool CanInteract => true;

    // Bounds của vật thể trong thế giới (tính từ mọi Renderer/Collider con)
    protected Bounds WorldBounds
    {
        get
        {
            if (!hasBounds || !Application.isPlaying)
            {
                cachedBounds = CalculateBounds();
                hasBounds = true;
            }
            return cachedBounds;
        }
    }

    public Vector3 Position =>
        iconAnchor != null ? iconAnchor.position : WorldBounds.center;

    public Vector3 IconWorldPosition =>
        iconAnchor != null ? iconAnchor.position : WorldBounds.center;

    // Khoảng cách ngang từ điểm p tới mép vật thể
    public float HorizontalDistanceTo(Vector3 p)
    {
        if (iconAnchor != null)
        {
            Vector3 d = iconAnchor.position - p;
            d.y = 0f;
            return d.magnitude;
        }

        Vector3 flat = p;
        flat.y = WorldBounds.center.y;
        Vector3 closest = WorldBounds.ClosestPoint(flat);
        closest.y = flat.y;
        return Vector3.Distance(closest, flat);
    }

    protected virtual void OnEnable()
    {
        hasBounds = false;
        all.Add(this);
    }

    protected virtual void OnDisable() => all.Remove(this);

    private Bounds CalculateBounds()
    {
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        if (rends.Length > 0)
        {
            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            return b;
        }

        Collider[] cols = GetComponentsInChildren<Collider>();
        if (cols.Length > 0)
        {
            Bounds b = cols[0].bounds;
            for (int i = 1; i < cols.Length; i++) b.Encapsulate(cols[i].bounds);
            return b;
        }

        return new Bounds(transform.position, Vector3.one * 0.5f);
    }

    public abstract void Interact(PlayerController player);
}