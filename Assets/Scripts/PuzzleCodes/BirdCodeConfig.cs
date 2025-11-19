using UnityEngine;

public enum BirdCodeColor { Green, Red, Yellow}
[CreateAssetMenu(menuName = "Puzzles/Bird Code Config")]
public class BirdCodeConfig : ScriptableObject
{

    [Range(0, 9)] public int green = 2;
    [Range(0, 9)] public int red = 4;
    [Range(0, 9)] public int yellow = 6;

    public int Get(BirdCodeColor c)
    {
        switch (c)
        {
            case BirdCodeColor.Green: return green;
            case BirdCodeColor.Red: return red;
            case BirdCodeColor.Yellow: return yellow;
            default: return 0;
        }
    }
}
