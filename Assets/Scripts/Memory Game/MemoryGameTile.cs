using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MemoryGameTile : MonoBehaviour
{
    [Header("Refs")]
    public MeshRenderer meshRenderer;   //tile's visual renderer
    public MemoryGameConfig config;     //shared config 

    [Header("Player Detection")]
    public string playerTag = "Player";
    public float landingSpeedThreashold = 1.25f;
    public float topEpsilon = 0.03f;        //near top surface

    [Header("Materials")]
    public Material defaultMaterial;    // What tiles show when hidden

    [HideInInspector] public int hiddenIndex = -1;  //which appearance is hidden on this tile

    Collider _col;
    public System.Action<MemoryGameTile> OnStomped;     //manager subscirbes 

    void Awake()
    {
        _col = GetComponent<Collider>();
        if(!meshRenderer) meshRenderer = GetComponent<MeshRenderer>();
        ShowDefault();
    }

    public void SetHiddenIndex(int idx)
    {
        hiddenIndex = idx;
    }

    public void ShowDefault()
    {
        if (!meshRenderer) return;
        if(defaultMaterial) meshRenderer.sharedMaterial = defaultMaterial;
    }

    public void ShowHiddenAppearance()
    {
        if (!meshRenderer) return;
        var mats = config?.appearanceMaterials;
        if (mats != null && hiddenIndex >= 0 && hiddenIndex < mats.Length)
        {
            meshRenderer.sharedMaterial = mats[hiddenIndex];
            return;
        }

        //Texture path (optional): swap mainTexture on default Material clone ()
        
    }

    private void OnCollisionEnter(Collision col)
    {
        var otherRoot = col.rigidbody ? col.rigidbody.transform.root : col.transform.root;
        if (!otherRoot.CompareTag(playerTag)) return;
        
        float topY = _col.bounds.max.y - topEpsilon;
        bool topByNormal = false, topByHeight = false;
        foreach(var c in col.contacts)
        {
            if (c.normal.y > 0.5f) topByNormal = true;
            if (c.point.y > topY) topByHeight = true;
        }
        if (!topByNormal && !topByHeight) return;

        float vyRel = col.relativeVelocity.y;
        float vyPlr = col.rigidbody ? col.rigidbody.velocity.y : 0f;
        bool landed = (vyRel < -landingSpeedThreashold) || (vyPlr < -landingSpeedThreashold);
        if (!landed) return;
        OnStomped?.Invoke(this);
    }
}
