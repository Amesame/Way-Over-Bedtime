using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManagerScript : MonoBehaviour
{
    // Singleton instance
    public static GameManagerScript Instance { get; private set; }

    // Input actions
    private InputAction toggleEyesAction;
    private InputAction togglePhoneAction;
    private InputAction togglePhonePowerAction;
    private InputAction toggleTutorialAction;
    private InputAction attackAction;

    // Parent check interval range
    [SerializeField] private float minParentCheckInterval = 10f;
    [SerializeField] private float maxParentCheckInterval = 15f;
    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject tutorialUI;

    // Game state
    private enum GameState
    {
        Playing,
        Checking
    }
    private GameState currentState = GameState.Playing;

    // Awake is called when the script instance is being loaded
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize input actions
        toggleEyesAction = InputSystem.actions.FindAction("ToggleEyes");
        togglePhoneAction = InputSystem.actions.FindAction("TogglePhone");
        togglePhonePowerAction = InputSystem.actions.FindAction("TogglePhonePower");
        toggleTutorialAction = InputSystem.actions.FindAction("ToggleTutorial");
        attackAction = InputSystem.actions.FindAction("Attack");

        // Ensure main game is active and jump scare is inactive at start
        mainGame.SetActive(true);
        jumpScare.SetActive(false);

        // Start the parent check coroutine
        StartCoroutine(ParentCheckCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        // Update eyes open value based on input
        float eyesOpenValue = 1 - toggleEyesAction.ReadValue<float>();
        PlayerScript.Instance.SetEyesOpenValue(eyesOpenValue);

        // Switch cameras based on eyes open value
        if (eyesOpenValue <= 0)
        {
            CameraManagerScript.Instance.CloseEyelids();
        }
        else
        {
            CameraManagerScript.Instance.OpenEyelids();
        }

        // Handle phone toggle inputs
        if (togglePhoneAction.triggered)
        {
            PlayerScript.Instance.ToggleHoldingPhone();
        }

        if (togglePhonePowerAction.triggered)
        {
            PlayerScript.Instance.TogglePhonePower();
        }

        // Handle tutorial toggle input
        if (toggleTutorialAction.triggered)
        {
            tutorialUI.SetActive(!tutorialUI.activeSelf);
        }

        // Handle attack input
        if (attackAction.triggered)
        {
            PlayerScript.Instance.Attack();
        }

        if (PlayerScript.Instance.ReturnPandaHealth() <= 0)
        {
            // Player has defeated the panda
            SceneManager.LoadScene("WinScene");
        }

        // If in checking state, evaluate player's hiding status
        if (currentState == GameState.Checking)
        {
            if (PlayerScript.Instance.GetEyesOpenValue() <= 0.1 &&
            !PlayerScript.Instance.IsPhoneOn() &&
            !PlayerScript.Instance.IsHoldingPhone())
            {
                // Player is hiding successfully
            }
            else
            {
                // Player failed to hide
                // Jump scare
                JumpScare();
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

        // Only trigger a check if the player isn't already hiding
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
        // Placeholder for any jump scare sequence logic
        mainGame.SetActive(false);
        jumpScare.SetActive(true);
        tutorialUI.SetActive(false);
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.jumpScareClip);
        Debug.Log("Jump Scare!");
        yield return new WaitForSeconds(2f); // Wait for 2 seconds to let the player see the jump scare
        SceneManager.LoadScene("DeathScene");
    }
}
