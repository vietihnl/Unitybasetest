using UnityEngine;

public class GoalZone : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    private bool reached;

    private void Awake()
    {
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (reached) return;
        if (!other.TryGetComponent(out PlayerController player)) return;
        if (player.IsDead) return;

        reached = true;
        player.SetLocked(true);
        winPanel.SetActive(true);
    }

}
