using System.Collections.Generic;
using UnityEngine;

public class XRayLensController : MonoBehaviour
{
    [Header("Lens")]
    public Transform lens;          // The lens transform (position in world space)
    public float radius = 0.12f;    // meters
    public float softness = 0.01f;  // meters

    [Header("Occluders (outer shell renderers)")]
    public List<Renderer> occluderRenderers;

    static readonly int LensPosID = Shader.PropertyToID("_LensWorldPos");
    static readonly int RadiusID = Shader.PropertyToID("_LensRadius");
    static readonly int SoftID = Shader.PropertyToID("_Softness");

    void LateUpdate()
    {
        if (!lens) return;
        Vector3 p = lens.position;

        foreach (var r in occluderRenderers)
        {
            if (!r) continue;
            // Use .materials to avoid writing into sharedMaterial if multiple instances differ
            var mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                var m = mats[i];
                if (!m) continue;
                if (m.HasProperty(LensPosID))
                {
                    m.SetVector(LensPosID, p);
                    m.SetFloat(RadiusID, radius);
                    m.SetFloat(SoftID, Mathf.Max(0.0005f, softness));
                }
            }
        }
    }
}