using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FrontDoor : InteractParent
{
    public override void Interact()
    {
        base.Interact();

        SceneManager.LoadSceneAsync("House");
    }
}
