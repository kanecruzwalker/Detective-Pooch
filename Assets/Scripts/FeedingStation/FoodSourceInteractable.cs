using UnityEngine; 
using TMPro;

public class FoodSourceInteractable : MonoBehaviour, IInteractable
{
    [Header("Servings")]
    [Min(0)] public int servings = 3;       //how many bites avaialable
    public float secondsPerServing = 90f;   //1.t minutes per spec

    [Header("Refs (optional)")]
    public TextMeshPro countLabel;      //3D label above bowl (optional)
    public AudioSource audioSource;     //optinoal sfx
    public AudioClip sfxEat;


    [Header("Behavior")]
    public bool hideWhenEmpty = true;               //hide bowl when empty
    public GameObject bowlVisual;                   //optional mesh to hide when empty
    public bool disableColliderWhenEmpty = true;

    Collider _col;

    void Awake()
    {
        _col = GetComponent<Collider>();
        RefreshVisuals();

    }

    public string GetPrompt(PlayerController p)
    {
        if (servings <= 0) return "";
        return "Eat Food (E)";
    }

    public void OnFocus(PlayerController p) { }
    public void OnDefocus(PlayerController p) { }

    public void Interact(PlayerController player)
    {
        if (servings <= 0 || !player) return;

        //Give sprint energy
        player.AddSprintEnergy(secondsPerServing);

        servings--;
        if (audioSource && sfxEat) audioSource.PlayOneShot(sfxEat);

        RefreshVisuals();
    }

    void RefreshVisuals()
    {
        if (countLabel) countLabel.text = servings > 0 ? servings.ToString() : "0";

        bool empty = servings <= 0;

        if (bowlVisual && hideWhenEmpty) bowlVisual.SetActive(!empty);
        if (_col && disableColliderWhenEmpty) _col.enabled = !empty;
    }
}
