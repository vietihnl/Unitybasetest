using UnityEngine;

public class MeasureSize : MonoBehaviour
{
    [ContextMenu("Measure")]
    void Measure()
    {
        var rends = GetComponentsInChildren<Renderer>();
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        Debug.Log($"{name} size = {b.size}");
    }
}