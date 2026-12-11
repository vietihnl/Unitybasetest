using UnityEngine;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject panel;
    [SerializeField] private float showDelay = 1.2f;

    private void Awake()
    {
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        player.Dead += OnPlayerDead;
    }
    private void OnDisable()
    {
        player.Dead -= OnPlayerDead;
    }

    private void OnPlayerDead()
    {
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(showDelay);
        panel.SetActive(true);
    }
}
