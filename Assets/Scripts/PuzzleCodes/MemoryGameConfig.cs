using UnityEngine;


[CreateAssetMenu(menuName = "Puzzles/Memory Game Config")]
public class MemoryGameConfig : ScriptableObject
{
    [Header("Grid")]
    [Min(1)] public int rows = 3;
    [Min(1)] public int cols = 4;

    [Header("Timing (seconds)")]
    [Min(1)] public int preGameCountdown = 10;      //rope pull -> countdown
    [Min(1)] public float revealSeconds = 10f;      //show all hidden tiles

    [Header("Rounds")]
    //target counts per round (5 total rounds)
    public int[] targetsPerRound = new int[] {2, 3, 4, 5, 6};

    [Header("Appearances")]
    // Exactly 6 unique appearances (material OR texture). Use one path:
    public Material[] appearanceMaterials = new Material[6];

    //If prefer textures, keep material null and assign textures instead.
    public Texture[] appearanceTextures = new Texture[0];

    public int TileCount => rows * cols;
}
