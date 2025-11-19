using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGrabbable 
{
    bool CanGrab(Transform byWho);
    void OnGrab(Transform mouthSocket); //parent to socket, disable physics
    void OnDrop();      //unparent, re-enable physics
}
