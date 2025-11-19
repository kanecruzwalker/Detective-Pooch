
using UnityEngine;

public class ShadowFollower : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;
    public Transform shadow;
    public LayerMask groundMask = ~0;

    [Header("Raycast")]
    public float raycastUp = 0.5f;
    public float raycastDown = 10f;
    public float yOffset = 0.02f;

    [Header("Height Response")]
    public float maxHeightForEffect = 2.5f;
    public Vector2 scaleAtGround = new Vector2(1.0f, 1.0f);
    public Vector2 scaleAtMax = new Vector2(0.6f, 0.6f);
    [Range(0f, 1f)] public float minAlphaAtMaxHeight = 0.25f;

    SpriteRenderer _sr;

    void Awake()
    {
        if(!shadow && transform.childCount > 0) shadow = transform.GetChild(0);
        if(shadow) _sr = shadow.GetComponentInChildren<SpriteRenderer>();
    }
    
    void LateUpdate()
    {
        if(!player || !shadow) return;

        Vector3 start = player.position + Vector3.up * raycastUp;
        if(Physics.Raycast(start, Vector3.down, out var hit, raycastUp + raycastDown, groundMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 pos = hit.point;
            pos.y += yOffset;
            shadow.position = pos;

            float height = Mathf.Max(0f, player.position.y - hit.point.y);
            float t = maxHeightForEffect > 0f ? Mathf.Clamp01(height / maxHeightForEffect) : 0f;

            Vector3 scale = Vector3.Lerp(
                new Vector3(scaleAtGround.x, scaleAtGround.y, 1f),
                new Vector3(scaleAtMax.x, scaleAtMax.y, 1f), t);

            if (_sr)
            {
                var c = _sr.color;
                c.a = Mathf.Lerp(1f, minAlphaAtMaxHeight, t);
                _sr.color = c;

            }
        }
        else
        {
            var p = shadow.position;
            p.x = player.position.x;
            p.z = player.position.z;
            shadow.position = p;
        }
    }
   
}
