using System.Collections;
using UnityEngine;

public class ParentVisualScript : MonoBehaviour
{
    public enum DoorState
    {
        Closed,
        Ajar,
        Open
    }

    [Header("Door Animation")]
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private Sprite doorClosedSprite;
    [SerializeField] private Sprite doorAjarSprite;
    [SerializeField] private Sprite doorOpenSprite;
    [SerializeField] private float doorStepDuration = 0.45f;

    private Animator animator;
    private SpriteRenderer parentRenderer;
    private Coroutine doorRoutine;
    private DoorState currentDoorState = DoorState.Closed;
    private bool targetOpening;
    private bool initialized;

    public DoorState CurrentDoorState => currentDoorState;
    public float DoorStepDuration => doorStepDuration;
    public SpriteRenderer DoorRenderer => doorRenderer;
    public SpriteRenderer ParentRenderer => parentRenderer;
    public Sprite DoorClosedSprite => doorClosedSprite;
    public Sprite DoorAjarSprite => doorAjarSprite;
    public Sprite DoorOpenSprite => doorOpenSprite;

    private void Awake()
    {
        EnsureInitialized();
        targetOpening = false;
        ApplyDoorState(DoorState.Closed);
    }

    private void OnDisable()
    {
        doorRoutine = null;
    }

    public void SetChecking(bool isChecking)
    {
        EnsureInitialized();

        if (animator != null)
        {
            animator.SetBool("IsChecking", isChecking);
        }

        if (!isActiveAndEnabled)
        {
            doorRoutine = null;
            targetOpening = isChecking;
            ApplyDoorState(isChecking ? DoorState.Open : DoorState.Closed);
            return;
        }

        if (isChecking)
        {
            if (currentDoorState == DoorState.Open && doorRoutine == null)
            {
                return;
            }

            if (doorRoutine != null && targetOpening)
            {
                return;
            }

            StartDoorTransition(true);
        }
        else
        {
            if (currentDoorState == DoorState.Closed && doorRoutine == null)
            {
                return;
            }

            if (doorRoutine != null && !targetOpening)
            {
                return;
            }

            StartDoorTransition(false);
        }
    }

    private void EnsureInitialized()
    {
        if (initialized)
        {
            return;
        }

        initialized = true;
        animator = GetComponent<Animator>();
        parentRenderer = GetComponent<SpriteRenderer>();

        if (doorRenderer == null && transform.parent != null)
        {
            Transform door = transform.parent.Find("Door");
            if (door != null)
            {
                doorRenderer = door.GetComponent<SpriteRenderer>();
            }
        }

        EnsureParentBehindDoor();
    }

    private void EnsureParentBehindDoor()
    {
        if (parentRenderer == null || doorRenderer == null)
        {
            return;
        }

        parentRenderer.sortingLayerID = doorRenderer.sortingLayerID;
        if (parentRenderer.sortingOrder >= doorRenderer.sortingOrder)
        {
            parentRenderer.sortingOrder = doorRenderer.sortingOrder - 1;
        }
    }

    private void StartDoorTransition(bool opening)
    {
        if (doorRoutine != null)
        {
            StopCoroutine(doorRoutine);
            doorRoutine = null;
        }

        targetOpening = opening;
        doorRoutine = StartCoroutine(AnimateDoor(opening));
    }

    private IEnumerator AnimateDoor(bool opening)
    {
        float stepSeconds = Mathf.Max(0.01f, doorStepDuration);

        if (opening)
        {
            if (currentDoorState != DoorState.Open)
            {
                ApplyDoorState(DoorState.Ajar);
                yield return new WaitForSeconds(stepSeconds);
                ApplyDoorState(DoorState.Open);
            }
        }
        else
        {
            if (currentDoorState != DoorState.Closed)
            {
                ApplyDoorState(DoorState.Ajar);
                yield return new WaitForSeconds(stepSeconds);
                ApplyDoorState(DoorState.Closed);
            }
        }

        doorRoutine = null;
    }

    private void ApplyDoorState(DoorState state)
    {
        currentDoorState = state;
        EnsureParentBehindDoor();

        if (doorRenderer != null)
        {
            Sprite targetSprite = state switch
            {
                DoorState.Closed => doorClosedSprite,
                DoorState.Ajar => doorAjarSprite,
                DoorState.Open => doorOpenSprite,
                _ => doorClosedSprite
            };

            if (targetSprite != null)
            {
                doorRenderer.sprite = targetSprite;
            }
        }

        if (parentRenderer != null)
        {
            parentRenderer.enabled = state != DoorState.Closed;
        }
    }
}
