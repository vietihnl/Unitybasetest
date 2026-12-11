using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;

public class InteractionManager : MonoBehaviour
{
    [Header("Set up")]
    [SerializeField] private PlayerController player;
    [SerializeField] private Animator animator;
    [SerializeField] private Button interactIcon;
    [SerializeField] private Camera cam;

    [Header("Time")]
    [SerializeField] private float interactDelay = 0.4f;
    [SerializeField] private float interactDuration = 0.8f;

    private Interactable current;
    private bool busy;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        interactIcon.onClick.AddListener(OnIconClicked);
        interactIcon.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (interactIcon != null) interactIcon.onClick.RemoveListener(OnIconClicked);

    }

    private void Update()
    {
        if(busy || player.IsDead)
        {
            HideIcon();
            return;
        }

        current = FindNearest();
        if(current == null)
        {
            HideIcon();
            return;
        }

        Vector3 screenPos = cam.WorldToScreenPoint(current.IconWorldPosition);
        if(screenPos.z<0f)
        {
            HideIcon();
            return;
        }

        interactIcon.gameObject.SetActive(true);
        interactIcon.transform.position = screenPos;
    }

    private Interactable FindNearest()
    {
        Interactable best = null;
        float bestDist = float.MaxValue;
        Vector3 p = transform.position;

        foreach(Interactable it in Interactable.All)
        {
            if (!it.CanInteract) continue;

            Vector3 d = it.Position - p;
            d.y = 0f;
            float dist = d.magnitude;

            if(dist<= it.InteractRadius && dist< bestDist)
            {
                best = it;
                bestDist = dist;
            }
        }
        return best;
    }

    private void HideIcon()
    {
        if (interactIcon.gameObject.activeSelf)
            interactIcon.gameObject.SetActive(false);
    }

    private void OnIconClicked()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (busy || current == null) return;
        StartCoroutine(InteractRoutine(current));
    }

    private IEnumerator InteractRoutine(Interactable target)
    {
        busy = true;
        HideIcon();
        player.SetLocked(true);

        Vector3 look = target.Position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(look);

        animator.SetTrigger("Interact");

        yield return new WaitForSeconds(interactDelay);
        target.Interact(player);

        yield return new WaitForSeconds(Mathf.Max(0f, interactDuration - interactDelay));

        player.SetLocked(false);
        busy = false;
    }
}
