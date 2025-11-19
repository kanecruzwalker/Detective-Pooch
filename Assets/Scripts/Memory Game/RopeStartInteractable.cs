
using UnityEngine;

public class RopeStartInteractable : MonoBehaviour, IInteractable
{
    public MemoryGameManager game;
    public string GetPrompt(PlayerController p) => game && game.CanStart ? "Pull to Start (E)" : "";
    public void OnFocus(PlayerController p) { }
    public void OnDefocus(PlayerController p) { }
    public void Interact(PlayerController player)
    {
        if (game) game.BeginFromRope();
        //TODO: paly rope pull animation / sound 
    }
}
