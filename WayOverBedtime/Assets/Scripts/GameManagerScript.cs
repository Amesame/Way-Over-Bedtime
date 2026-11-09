using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.SceneManagement;
using System.Collections;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class GameManagerScript : MonoBehaviour
{
    // Singleton instance
    public static GameManagerScript Instance { get; private set; }

    // Parent check interval range
    [SerializeField] private float minParentCheckInterval = 10f;
    [SerializeField] private float maxParentCheckInterval = 15f;
    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject tutorialUI;

    // Gesture tracking variables
    private Vector2 touchStartPos;
    private float touchStartTime;
    private bool isTrackingTouch = false;
    private int trackedFingerIndex = -1;

    // Mouse fallback tracking for Unity Editor / PC
    private Vector2 mouseStartPos;
    private float mouseStartTime;
    private bool isTrackingMouse = false;

    // Game state
    private enum GameState
    {
        Playing,
        Checking
    }
    private GameState currentState = GameState.Playing;

    void Awake()
    {
        // Singleton pattern implementation
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Start()
    {
        // Ensure main game is active and jump scare is inactive at start
        mainGame.SetActive(true);
        jumpScare.SetActive(false);

        // Start the parent check coroutine
        StartCoroutine(ParentCheckCoroutine());
    }

    void Update()
    {
        HandleInputs();

        if (PlayerScript.Instance.ReturnPandaHealth() <= 0)
        {
            // Player has defeated the panda
            SceneManager.LoadScene("WinScene");
        }

        // If in checking state, evaluate player's hiding status
        if (currentState == GameState.Checking)
        {
            if (PlayerScript.Instance.GetEyesOpenValue() <= 0.1f &&
                !PlayerScript.Instance.IsPhoneOn() &&
                !PlayerScript.Instance.IsHoldingPhone())
            {
                // Player is hiding successfully
            }
            else
            {
                // Player failed to hide
                JumpScare();
            }
        }
    }

    private void HandleInputs()
    {
        // -------------------------------------------------------------
        // 1. Hold 2 fingers on screen: Close eyes & hold breath
        // -------------------------------------------------------------
        bool isClosingEyes = Touch.activeTouches.Count >= 2;

        // Editor / PC fallback (Space / Shift / Right-click)
        if (!isClosingEyes)
        {
            if (Keyboard.current != null && (Keyboard.current.spaceKey.isPressed || Keyboard.current.shiftKey.isPressed))
            {
                isClosingEyes = true;
            }
            else if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                isClosingEyes = true;
            }
        }

        float eyesOpenValue = isClosingEyes ? 0f : 1f;
        PlayerScript.Instance.SetEyesOpenValue(eyesOpenValue);

        if (eyesOpenValue <= 0f)
        {
            CameraManagerScript.Instance.CloseEyelids();
        }
        else
        {
            CameraManagerScript.Instance.OpenEyelids();
        }

        // Calculate gesture thresholds scaled to screen DPI or height
        float minSwipeDistance = Screen.dpi > 0 ? (Screen.dpi * 0.4f) : (Screen.height * 0.08f);
        float maxTapDistance = Screen.dpi > 0 ? (Screen.dpi * 0.15f) : (Screen.height * 0.03f);
        float maxTapDuration = 0.4f;

        // -------------------------------------------------------------
        // 2 & 3. 1-finger gestures: Swipe Up (pull phone) / Swipe Down (put away) / Tap (play minigame)
        // -------------------------------------------------------------
        if (Touch.activeTouches.Count == 1)
        {
            Touch touch = Touch.activeTouches[0];

            if (touch.phase == TouchPhase.Began)
            {
                isTrackingTouch = true;
                trackedFingerIndex = touch.finger.index;
                touchStartPos = touch.screenPosition;
                touchStartTime = Time.unscaledTime;
            }
            else if (touch.phase == TouchPhase.Ended && isTrackingTouch && touch.finger.index == trackedFingerIndex)
            {
                isTrackingTouch = false;
                Vector2 delta = touch.screenPosition - touchStartPos;
                float distance = delta.magnitude;
                float duration = Time.unscaledTime - touchStartTime;

                // Check vertical swipe
                if (Mathf.Abs(delta.y) >= minSwipeDistance && Mathf.Abs(delta.y) > Mathf.Abs(delta.x) * 1.2f)
                {
                    if (delta.y > 0)
                    {
                        PlayerScript.Instance.PullPhoneOut();
                    }
                    else
                    {
                        PlayerScript.Instance.PutPhoneAway();
                    }
                }
                // Check tap
                else if (distance <= maxTapDistance && duration <= maxTapDuration)
                {
                    HandleScreenTap(touch.screenPosition);
                }
            }
            else if (touch.phase == TouchPhase.Canceled)
            {
                isTrackingTouch = false;
            }
        }
        else
        {
            // Reset 1-finger tracking when 0 or >1 fingers are touching
            isTrackingTouch = false;
        }

        // -------------------------------------------------------------
        // Unity Editor / PC Mouse & Keyboard fallback
        // -------------------------------------------------------------
        if (Touch.activeTouches.Count == 0 && Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                isTrackingMouse = true;
                mouseStartPos = Mouse.current.position.ReadValue();
                mouseStartTime = Time.unscaledTime;
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame && isTrackingMouse)
            {
                isTrackingMouse = false;
                Vector2 delta = Mouse.current.position.ReadValue() - mouseStartPos;
                float distance = delta.magnitude;
                float duration = Time.unscaledTime - mouseStartTime;

                if (Mathf.Abs(delta.y) >= minSwipeDistance && Mathf.Abs(delta.y) > Mathf.Abs(delta.x) * 1.2f)
                {
                    if (delta.y > 0)
                    {
                        PlayerScript.Instance.PullPhoneOut();
                    }
                    else
                    {
                        PlayerScript.Instance.PutPhoneAway();
                    }
                }
                else if (distance <= maxTapDistance && duration <= maxTapDuration)
                {
                    HandleScreenTap(Mouse.current.position.ReadValue());
                }
            }
        }

        // Optional keyboard testing shortcuts in Editor / Standalone
        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            {
                PlayerScript.Instance.PullPhoneOut();
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
            {
                PlayerScript.Instance.PutPhoneAway();
            }

            if (Keyboard.current.tabKey.wasPressedThisFrame && tutorialUI != null)
            {
                tutorialUI.SetActive(!tutorialUI.activeSelf);
            }
        }
    }

    private void HandleScreenTap(Vector2 screenPosition)
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        Vector3 worldPoint = mainCam.ScreenToWorldPoint(screenPosition);
        if (PlayerScript.Instance != null && PlayerScript.Instance.PlayerVisual != null)
        {
            if (PlayerScript.Instance.PlayerVisual.IsPointOnPhoneScreen(worldPoint))
            {
                PlayerScript.Instance.Attack();
            }
        }
    }

    // Coroutine to handle parent checks at random intervals
    IEnumerator ParentCheckCoroutine()
    {
        Debug.Log("Scheduling next parent check...");

        // Wait for a random time while the player is playing
        float waitTime = Random.Range(minParentCheckInterval, maxParentCheckInterval);
        yield return new WaitForSeconds(waitTime);

        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.parentFootstepsClip);
        yield return new WaitForSeconds(4f);

        // Tell the ParentAI to start its "Tell"
        yield return ParentScript.Instance.CheckCoroutine();

        // Restart the loop to schedule the *next* check
        Debug.Log("Parent check over.");
        StartCoroutine(ParentCheckCoroutine());
    }

    // Methods to change game state
    public void Check()
    {
        currentState = GameState.Checking;
    }

    public void EndCheck()
    {
        currentState = GameState.Playing;
    }

    void JumpScare()
    {
        // Start the jump scare sequence
        StartCoroutine(JumpScareCoroutine());
    }

    IEnumerator JumpScareCoroutine()
    {
        mainGame.SetActive(false);
        jumpScare.SetActive(true);
        if (tutorialUI != null) tutorialUI.SetActive(false);
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.jumpScareClip);
        Debug.Log("Jump Scare!");
        yield return new WaitForSeconds(2f); // Wait for 2 seconds to let the player see the jump scare
        SceneManager.LoadScene("DeathScene");
    }
}
