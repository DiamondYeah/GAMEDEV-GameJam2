using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Highlights this enemy while active: a solid silhouette when it is hidden behind walls,
/// and a tint with a glowing rim when it is in plain view.
/// Put it on the enemy root. Call SetHighlighted(true/false) from the Scrying Eye item.
/// It builds hidden copies of the enemy's meshes that use the Custom/ScrySilhouette shader
/// (works with animated skinned meshes too).
/// </summary>
public class EnemySilhouette : MonoBehaviour
{
    [Header("Look")]
    [Tooltip("Optional. A material using the Custom/ScrySilhouette shader. " +
             "Leave empty to create the materials automatically from the settings below.")]
    [SerializeField] private Material silhouetteMaterial;
    [SerializeField] private Color silhouetteColor = new Color(1f, 0.15f, 0.15f, 0.85f);
    [Tooltip("Strength of the tint on the enemy when it is in plain view (0 = no tint).")]
    [Range(0f, 1f)]
    [SerializeField] private float visibleAlpha = 0.3f;
    [Tooltip("How much brighter the edges glow when the enemy is in plain view.")]
    [Range(0f, 5f)]
    [SerializeField] private float rimStrength = 3f;

    [Header("Renderers")]
    [Tooltip("Optional. Leave empty to auto-find every mesh renderer on this enemy. " +
             "Auto-find skips renderers on a different layer than the enemy root " +
             "(so things like a minimap icon aren't copied).")]
    [SerializeField] private Renderer[] renderers;

    [Header("Testing")]
    [Tooltip("Turn the highlight on as soon as the game starts.")]
    [SerializeField] private bool highlightOnStart = false;

    private Material hiddenMaterial;   // draws only where the enemy is behind something
    private Material visibleMaterial;  // draws only where the enemy is in view
    private readonly List<GameObject> clones = new List<GameObject>();
    private bool built;

    public bool IsHighlighted { get; private set; }

    private void Start()
    {
        if (highlightOnStart)
            SetHighlighted(true);
    }

    private void OnDestroy()
    {
        // The clone objects are children, so they are destroyed with the enemy.
        if (hiddenMaterial != null) Destroy(hiddenMaterial);
        if (visibleMaterial != null) Destroy(visibleMaterial);
    }

    public void SetHighlighted(bool on)
    {
        if (on && !built)
            Build();

        IsHighlighted = on;

        foreach (GameObject clone in clones)
        {
            if (clone != null)
                clone.SetActive(on);
        }
    }

    // Right-click the component header in Play mode to test it.
    [ContextMenu("Toggle Highlight")]
    private void ToggleHighlight()
    {
        SetHighlighted(!IsHighlighted);
    }

    private void Build()
    {
        built = true;

        if (!CreateMaterials())
            return;

        Renderer[] sources = (renderers != null && renderers.Length > 0) ? renderers : FindSourceRenderers();

        foreach (Renderer source in sources)
        {
            if (source is SkinnedMeshRenderer skinned)
                CloneSkinned(skinned);
            else if (source is MeshRenderer meshRenderer)
                CloneMesh(meshRenderer);
        }
    }

    private bool CreateMaterials()
    {
        Shader shader = null;

        if (silhouetteMaterial == null)
        {
            shader = Shader.Find("Custom/ScrySilhouette");
            if (shader == null)
            {
                Debug.LogWarning("EnemySilhouette: shader 'Custom/ScrySilhouette' not found. " +
                                 "Make sure ScrySilhouette.shader is in the project (and assign a material for builds).", this);
                return false;
            }
        }

        hiddenMaterial = MakeMaterial(shader, true);
        visibleMaterial = MakeMaterial(shader, false);
        return true;
    }

    private Material MakeMaterial(Shader shader, bool hidden)
    {
        Material m = silhouetteMaterial != null ? new Material(silhouetteMaterial) : new Material(shader);

        // Hidden copy: only behind walls, flat color. Visible copy: only in view, with a glowing rim.
        SetFloatIfExists(m, "_ZTest", (float)(hidden ? CompareFunction.Greater : CompareFunction.LessEqual));
        SetFloatIfExists(m, "_RimStrength", hidden ? 0f : rimStrength);

        if (silhouetteMaterial == null)
        {
            Color c = silhouetteColor;
            if (!hidden) c.a = visibleAlpha;
            m.color = c;
        }

        m.renderQueue = hidden ? 3010 : 3011;
        return m;
    }

    private static void SetFloatIfExists(Material m, string property, float value)
    {
        if (m.HasProperty(property))
            m.SetFloat(property, value);
    }

    private Renderer[] FindSourceRenderers()
    {
        List<Renderer> found = new List<Renderer>();

        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != gameObject.layer) continue;
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
                found.Add(r);
        }

        return found.ToArray();
    }

    private void CloneMesh(MeshRenderer source)
    {
        MeshFilter filter = source.GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null) return;

        foreach (Material material in new[] { hiddenMaterial, visibleMaterial })
        {
            GameObject go = NewCloneObject(source);
            go.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;

            MeshRenderer clone = go.AddComponent<MeshRenderer>();
            SetupClone(clone, filter.sharedMesh.subMeshCount, material);
        }
    }

    private void CloneSkinned(SkinnedMeshRenderer source)
    {
        if (source.sharedMesh == null) return;

        foreach (Material material in new[] { hiddenMaterial, visibleMaterial })
        {
            GameObject go = NewCloneObject(source);

            SkinnedMeshRenderer clone = go.AddComponent<SkinnedMeshRenderer>();
            clone.sharedMesh = source.sharedMesh;
            clone.bones = source.bones;          // shares the same bones, so it follows the animation
            clone.rootBone = source.rootBone;
            clone.localBounds = source.localBounds;
            clone.updateWhenOffscreen = source.updateWhenOffscreen;

            SetupClone(clone, source.sharedMesh.subMeshCount, material);
        }
    }

    private GameObject NewCloneObject(Renderer source)
    {
        GameObject go = new GameObject(source.name + "_Highlight");
        go.layer = source.gameObject.layer;
        go.transform.SetParent(source.transform, false);
        go.SetActive(false);

        clones.Add(go);
        return go;
    }

    private static void SetupClone(Renderer clone, int subMeshCount, Material material)
    {
        Material[] materials = new Material[Mathf.Max(1, subMeshCount)];
        for (int i = 0; i < materials.Length; i++)
            materials[i] = material;

        clone.sharedMaterials = materials;
        clone.shadowCastingMode = ShadowCastingMode.Off;
        clone.receiveShadows = false;
    }
}