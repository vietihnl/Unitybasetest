using UnityEngine;
using System.Collections;

public class PlatformButton : Interactable
{
    [SerializeField] private Platform[] platforms;
    [SerializeField] private float delayBetween = 0.25f;

    private bool used;

    public override bool CanInteract => !used;

    public override void Interact(PlayerController player)
    {
        if (used) return;
        used = true;
        StartCoroutine(OpenAll());
    }

    private void TestOpen() => Interact(null);

    private IEnumerator OpenAll()
    {
        foreach(Platform p in platforms)
        {
            if (p != null) p.Open();
            yield return new WaitForSeconds(delayBetween);

        }
    }

    
}
