using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    void Interact(PlayerController player); //called on E
    string GetPrompt(PlayerController player);  //Optional Hud Prompt
    void OnFocus(PlayerController player);      //Optional highlight start
    void OnDefocus(PlayerController player);    //Optional highlight end
}
