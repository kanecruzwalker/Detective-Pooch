
using UnityEngine;

public class BirdBathVisual : MonoBehaviour
{

    [Header("Water child (a cube)")]
    [SerializeField] Transform water;




    [Header("Geometry")]
    [Tooltip("Local Y of the basin bottom (where the water sits when empty). Set this to the top of your Base slab in local space.")]
    public float bottomLocalY = 0f;

    [Tooltip("Water scale of X/Z when Full. Match this to the inner space between rims.")]
    public Vector2 fullScaleXZ = new Vector2(0.8f, 0.8f);

    [Tooltip("Water height (local Y scale) when Full.")]
    public float fullHeight = 0.12f;

    [Header("Start State")]
    [Range(0f, 1f)] public float startFill01 = 0f;

     void Awake()
    {
        ApplyFill(startFill01);
    }


    /// <summary>
    /// t = 0.1 (empty..fill) Scales Y and positions the water so it resets on the bottom.
    /// </summary>

    public void SetFill01(float t)
    {
        ApplyFill(Mathf.Clamp01(t));
    }

    void ApplyFill(float t)
    {
        if (!water) return;

        float h = Mathf.Max(0.001f, fullHeight * t); //tiny min so it's visible when just filled
        water.localScale = new Vector3(fullScaleXZ.x, h, fullScaleXZ.y);

        //center of a scaled cube sits at its middle, so raise by half its height from the bottom
        var p = water.localPosition;
        p.y = bottomLocalY + h * 0.5f;
        water.localPosition = p;

        //Toggle Visibility
        water.gameObject.SetActive(t > 0f);
    }
}
