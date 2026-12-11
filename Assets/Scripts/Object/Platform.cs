using System.Collections;
using UnityEngine;

public class Platform : MonoBehaviour
{
    private enum Axis { X, Y, Z }

    
    [SerializeField] private Axis extendAxis = Axis.Z;          
    [SerializeField] private bool wallOnNegativeSide = true;    
    [SerializeField] private float closedScaleRatio = 0.02f;    
    [SerializeField] private bool hideWhenClosed = true;        
    [SerializeField] private float duration = 1.2f;
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 openScale;
    private Vector3 anchorLocal;      
    private Vector3 anchorWorldFixed;
    private Renderer[] renderers;
    private bool isOpen;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        openScale = transform.localScale;
        anchorLocal = ComputeAnchorLocal();
        anchorWorldFixed = transform.TransformPoint(anchorLocal);

        SetExtent(closedScaleRatio);
        SetVisible(!hideWhenClosed);
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        SetVisible(true);
        StartCoroutine(ExtendRoutine());
    }

    private IEnumerator ExtendRoutine()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            float k = ease.Evaluate(Mathf.Clamp01(t));
            SetExtent(Mathf.Lerp(closedScaleRatio, 1f, k));
            yield return null;
        }
        SetExtent(1f);
    }

    private void SetExtent(float ratio)
    {
        Vector3 s = openScale;
        s[(int)extendAxis] = openScale[(int)extendAxis] * ratio;
        transform.localScale = s;

        transform.position += anchorWorldFixed - transform.TransformPoint(anchorLocal);
    }

    private void SetVisible(bool visible)
    {
        if (renderers == null) return;
        foreach (Renderer r in renderers)
            if (r != null) r.enabled = visible;
    }

    
    private Vector3 ComputeAnchorLocal()
    {
        MeshFilter[] filters = GetComponentsInChildren<MeshFilter>();
        bool init = false;
        Bounds b = new Bounds();

        foreach (MeshFilter mf in filters)
        {
            if (mf.sharedMesh == null) continue;
            Bounds mb = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = mb.center + Vector3.Scale(mb.extents, new Vector3(
                    (i & 1) == 0 ? -1f : 1f,
                    (i & 2) == 0 ? -1f : 1f,
                    (i & 4) == 0 ? -1f : 1f));
                Vector3 local = transform.InverseTransformPoint(mf.transform.TransformPoint(corner));

                if (!init) { b = new Bounds(local, Vector3.zero); init = true; }
                else b.Encapsulate(local);
            }
        }

        if (!init) return Vector3.zero;

        int a = (int)extendAxis;
        Vector3 anchor = b.center;
        anchor[a] = wallOnNegativeSide ? b.min[a] : b.max[a];
        return anchor;
    }

    
}