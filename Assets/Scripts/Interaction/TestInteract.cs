using UnityEngine;

public class TestInteract : Interactable
{
    public override void Interact(PlayerController player)
    {
        Debug.Log($"Da tuong tac voi {name}");
    }
}
