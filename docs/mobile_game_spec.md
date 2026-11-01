# Mobile Game Specification: *Way Over Bedtime*

## 1. Game Overview & High Concept

* **Title**: *Way Over Bedtime*
* **Platform**: Mobile (iOS & Android)
* **Genre**: Suspense / Reflex / Stealth Microgame
* **Target Audience**: Mobile players who enjoy immersive, tension-driven stealth microgames (*Five Nights at Freddy's*, *WarioWare*, *Granny*).
* **High Concept**: A gesture-driven meta-horror game where holding your smartphone mirrors playing on a phone under bedcovers late at night. The screen is free of virtual gamepads—every action uses natural touchscreen gestures: swiping your phone in and out of the blankets, resting two fingers on the screen to pretend to sleep, and frantically tapping to beat the bedtime boss.
* **Core Loop**:
  1. **Grind**: Swipe up to pull out the phone and tap rapidly on the in-game screen to defeat the bedtime boss.
  2. **Detect**: Listen and feel for incoming parent footsteps via binaural audio, rhythmic haptics, and visual shadows.
  3. **Hide**: Swipe down to stash the phone under the covers, then rest two fingers on the screen to hold eyes shut before the door opens.
  4. **Survive or Scare**: Endure the inspection. Survive to resume gaming, or get caught for an immediate jumpscare.

---

## 2. Core Game Loop & State Flow

```mermaid
stateDiagram-v2
    [*] --> InBed: Start Night

    state InBed {
        [*] --> PhoneStowed
        PhoneStowed --> PhoneActive: Swipe Up (Retrieve Phone)
        PhoneActive --> PhoneStowed: Swipe Down (Stash Phone)
        PhoneActive --> AttackingPanda: 1-Finger Tap on Virtual Screen
        AttackingPanda --> PhoneActive: Cooldown (1.0s)
    }

    InBed --> WarningPhase: Random Timer (10–15s)

    state WarningPhase {
        [*] --> FootstepsApproaching: Footstep SFX + Rhythmic Haptics (4s)
    }

    WarningPhase --> InspectionPhase: Door Squeaks Open (5s)

    state InspectionPhase {
        [*] --> EvaluateStealth
        EvaluateStealth --> Safe: 2 Fingers on Screen (Eyes Closed) AND Phone Stowed
        EvaluateStealth --> Caught: Less than 2 Fingers OR Phone Active
    }

    Safe --> InBed: Parent Leaves Doorway
    Caught --> JumpScare: Screamer SFX + Heavy Continuous Haptic Burst
    JumpScare --> GameOver: Load DeathScene
```

### 2.1 The Bedtime Minigame (Panda Battle)
* **Objective**: Deplete the "Panda" boss health from 60 to 0.
* **Attack Input**: Single-finger tap directly on the active in-game phone screen deals 1 damage.
* **Attack Cooldown**: 1.0 second delay between strikes.
* **Visual States**:
  * **Default**: Rabbit and Panda face-off scene.
  * **Stabbed**: Rabbit strikes Panda; health bar shrinks proportionally.
* **Victory Condition**: Depleting Panda health to 0 triggers `WinScene`.

### 2.2 The Parent Intrusion Cycle
* **Timer**: Triggers randomly between 10.0 and 15.0 seconds after the previous check ends.
* **Warning Phase (4.0 seconds)**:
  * Footstep SFX plays.
  * Rhythmic haptic pulses synchronize with footsteps for silent-mode play.
  * A subtle shadow creeps underneath the bedroom door frame.
* **Inspection Phase (5.0 seconds)**:
  * Door swings open with audio cue.
  * Parent silhouette appears in the doorway with breathing audio.
* **Stealth Conditions for Survival**:
  Both criteria must be maintained continuously while the parent is watching:
  1. **Eyes Shut**: The player must be actively resting **2 fingers on the screen**.
  2. **Phone Stashed**: The in-game phone must be tucked under the covers via a **Swipe Down**.
* **Defeat Condition**:
  Failing either condition during inspection triggers the jumpscare sequence:
  * Camera snaps to the screaming face visual.
  * Sudden loud scream audio + continuous device vibration.
  * 2.0-second delay before loading `DeathScene`.

---

## 3. Gesture-Driven Mobile Controls & UI

To maximize tension and immersion, the game uses **no on-screen virtual buttons**. The entire screen acts as a responsive multi-touch surface.

```
+-----------------------------------------------------------------------------+
| [Tutorial / ?]                                          [Panda Health Bar]  |
|                                                                             |
|  (Doorway / Parent Silhouette)                                              |
|                                                                             |
|                                    +---------------------+                  |
|                                    |    VIRTUAL PHONE    |                  |
|                                    | (1-Finger Tap: Hit) |                  |
|   TWO-FINGER HOLD ANYWHERE         |                     |                  |
|   ========================         +---------------------+                  |
|      (Closes Eyelids)                         ^ |                           |
|                                               | |  SWIPE UP: Take Out       |
|                                               | v  SWIPE DOWN: Stash        |
+-----------------------------------------------------------------------------+
```

### 3.1 Gesture Breakdown

| Action | Touch Gesture | Target Area | Game Response |
| :--- | :--- | :--- | :--- |
| **Retrieve Phone** | **Swipe Up** ($\ge 80\text{ px}$) | Right / Lower screen | Phone slides up into hands $\rightarrow$ Screen powers on $\rightarrow$ Minigame music resumes |
| **Stash Phone** | **Swipe Down** ($\le -80\text{ px}$) | Right / Lower screen | Phone slides under bedcovers $\rightarrow$ Screen turns off $\rightarrow$ Minigame music mutes |
| **Close Eyes** | **2 Fingers Held Down** | Anywhere on screen | Eyelids slide shut $\rightarrow$ View blacks out $\rightarrow$ Soft breathing audio plays |
| **Open Eyes** | **Fewer than 2 Fingers** | Anywhere on screen | Eyelids snap open $\rightarrow$ View restores $\rightarrow$ Inhaling breath SFX plays |
| **Attack Panda** | **Single Tap** | On the virtual phone | Deals 1 damage $\rightarrow$ Cooldown activates $\rightarrow$ Light haptic tap |

### 3.2 Gesture Conflict Resolution
Because all three primary actions use touch, the gesture processor follows a strict hierarchy:
1. **Multi-Touch Check (Highest Priority)**:
   * Whenever `Touch.activeTouches.Count >= 2`, the game immediately enters the **Eyes Closed** state.
   * Single-finger gestures (taps or swipes) are suppressed while 2 fingers are touching the screen.
2. **Swipe vs. Tap Disambiguation**:
   * When only 1 finger is down:
     * If the finger moves vertically beyond a travel threshold ($\pm 80\text{ px}$):
       * Upward $\rightarrow$ triggers `RetrievePhone()`.
       * Downward $\rightarrow$ triggers `StashPhone()`.
     * If the finger releases with movement under the threshold and the touch began inside the virtual phone area $\rightarrow$ triggers `Attack()`.

---

## 4. Mobile Screen Adaptability & Safe Areas

* **Screen Orientation**: Locked to `LandscapeLeft` & `LandscapeRight`.
* **Resolution Independence**:
  * **Canvas Scaler**: `Scale With Screen Size`.
  * **Reference Resolution**: `1920 x 1080` (16:9).
  * **Match Mode**: `0.5` (balanced width/height scaling).
* **Safe Area Handling**:
  * Vital visual information (Panda health bar, subtle tutorial hint) is parented under a Safe Area anchor that queries `Screen.safeArea`.
  * Touch gesture recognition spans the full physical display, allowing players to place two fingers anywhere on the glass naturally without worrying about notch cutouts.

---

## 5. Audio, Haptics & Sensory Design

Multi-sensory cues ensure complete gameplay clarity even when the device volume is muted:

| Game Event | Audio Feedback | Mobile Haptic Pattern | Visual Tell (Silent Mode) |
| :--- | :--- | :--- | :--- |
| **Footsteps Approaching** | `parentFootstepsClip` | 4x rhythmic soft thumps matching steps | Subtle dark vignette pulses at screen edges |
| **Door Opens** | `parentCheckClip` (Creak) | Sharp medium click | Bedroom door angle swings open; hallway light shifts |
| **Parent Breathing** | `parentBreatheClip` | Low ambient vibration tick | Silhouette sways gently in the doorway |
| **Panda Attacked** | Minigame impact SFX | Crisp light tap | Panda flashes white + damage strike sprite |
| **Phone Stashed / Out** | `phoneToggleClip` | Quick double tap | Smooth slide animation into/out of blankets |
| **Jumpscare** | `jumpScareClip` (Loud screech) | Heavy continuous vibration (1.5s) | Fullscreen flash to jumpscare visual |

---

## 6. Technical Architecture & Script Implementation

### 6.1 Gesture Controller (`MobileGestureManager.cs`)
Handles all touch gestures cleanly via Unity's Enhanced Touch API:

```csharp
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class MobileGestureManager : MonoBehaviour
{
    [SerializeField] private float swipeThresholdPixels = 80f;
    [SerializeField] private RectTransform phoneTouchArea;

    private Vector2 touchStartPos;
    private bool isSwiping = false;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        int touchCount = Touch.activeTouches.Count;

        // 1. Two-finger hold closes eyes; releasing opens them
        if (touchCount >= 2)
        {
            PlayerScript.Instance.SetEyesOpenValue(0.0f);
            CameraManagerScript.Instance.CloseEyelids();
            return;
        }
        else
        {
            PlayerScript.Instance.SetEyesOpenValue(1.0f);
            CameraManagerScript.Instance.OpenEyelids();
        }

        // 2. Single-finger gestures (Swipe up/down for phone, tap to attack)
        if (touchCount == 1)
        {
            Touch singleTouch = Touch.activeTouches[0];

            switch (singleTouch.phase)
            {
                case UnityEngine.InputSystem.TouchPhase.Began:
                    touchStartPos = singleTouch.screenPosition;
                    isSwiping = false;
                    break;

                case UnityEngine.InputSystem.TouchPhase.Moved:
                    float deltaY = singleTouch.screenPosition.y - touchStartPos.y;
                    if (Mathf.Abs(deltaY) > swipeThresholdPixels && !isSwiping)
                    {
                        isSwiping = true;
                        if (deltaY > 0)
                        {
                            // Swiped Up: Take out phone
                            PlayerScript.Instance.SetPhoneState(true);
                        }
                        else
                        {
                            // Swiped Down: Stash phone under covers
                            PlayerScript.Instance.SetPhoneState(false);
                        }
                    }
                    break;

                case UnityEngine.InputSystem.TouchPhase.Ended:
                    // If finger was released without swiping, evaluate as a tap on the phone
                    if (!isSwiping)
                    {
                        if (RectTransformUtility.RectangleContainsScreenPoint(phoneTouchArea, singleTouch.screenPosition))
                        {
                            PlayerScript.Instance.Attack();
                        }
                    }
                    break;
            }
        }
    }
}
```

### 6.2 Player System (`PlayerScript.cs`)
```csharp
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [SerializeField] private PlayerVisualScript playerVisual;
    [SerializeField] private float attackCooldown = 1.0f;
    [SerializeField] private int maxPandaHealth = 60;

    private float eyesOpenValue = 1.0f;
    public bool IsPhoneActive { get; private set; } = false;
    private int currentPandaHealth;
    private bool canAttack = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        currentPandaHealth = maxPandaHealth;
    }

    public void SetEyesOpenValue(float value) => eyesOpenValue = value;
    public float GetEyesOpenValue() => eyesOpenValue;

    public void SetPhoneState(bool active)
    {
        if (IsPhoneActive == active) return;

        IsPhoneActive = active;
        playerVisual.SetPhone(IsPhoneActive);
        playerVisual.SetPhonePower(IsPhoneActive);

        if (IsPhoneActive)
        {
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
            AudioManagerScript.Instance.PlayMusic(AudioManagerScript.Instance.phonePowerToggleClip);
        }
        else
        {
            AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.phoneToggleClip);
            AudioManagerScript.Instance.PauseMusic();
        }
    }

    public void Attack()
    {
        if (IsPhoneActive && canAttack)
        {
            currentPandaHealth--;
            playerVisual.SetPandaHealth((float)currentPandaHealth / maxPandaHealth);
            playerVisual.SetGameUIToStabbed();

            canAttack = false;
            Invoke(nameof(ResetAttackCooldown), attackCooldown);

            #if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
            #endif
        }
    }

    private void ResetAttackCooldown()
    {
        canAttack = true;
        playerVisual.SetGameUIToNormal();
    }

    public int GetPandaHealth() => currentPandaHealth;
}
```

### 6.3 Game Loop & Inspection Logic (`GameManagerScript.cs`)
```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance { get; private set; }

    [SerializeField] private float minParentCheckInterval = 10f;
    [SerializeField] private float maxParentCheckInterval = 15f;
    [SerializeField] private GameObject jumpScare;
    [SerializeField] private GameObject mainGame;
    [SerializeField] private GameObject tutorialUI;

    private enum GameState { Playing, Checking }
    private GameState currentState = GameState.Playing;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = 60;

        mainGame.SetActive(true);
        jumpScare.SetActive(false);

        StartCoroutine(ParentCheckCoroutine());
    }

    void Update()
    {
        if (PlayerScript.Instance.GetPandaHealth() <= 0)
        {
            SceneManager.LoadScene("WinScene");
            return;
        }

        // Stealth evaluation during parent inspection
        if (currentState == GameState.Checking)
        {
            bool isSleeping = PlayerScript.Instance.GetEyesOpenValue() <= 0.1f;
            bool isPhoneHidden = !PlayerScript.Instance.IsPhoneActive;

            if (!isSleeping || !isPhoneHidden)
            {
                JumpScare();
            }
        }
    }

    IEnumerator ParentCheckCoroutine()
    {
        float waitTime = Random.Range(minParentCheckInterval, maxParentCheckInterval);
        yield return new WaitForSeconds(waitTime);

        // Warning phase (footsteps)
        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.parentFootstepsClip);
        yield return new WaitForSeconds(4f);

        // Inspection phase
        yield return ParentScript.Instance.CheckCoroutine();

        // Loop
        StartCoroutine(ParentCheckCoroutine());
    }

    public void Check() => currentState = GameState.Checking;
    public void EndCheck() => currentState = GameState.Playing;

    void JumpScare() => StartCoroutine(JumpScareCoroutine());

    IEnumerator JumpScareCoroutine()
    {
        mainGame.SetActive(false);
        jumpScare.SetActive(true);
        tutorialUI.SetActive(false);

        AudioManagerScript.Instance.PlaySFX(AudioManagerScript.Instance.jumpScareClip);

        #if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
        #endif

        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("DeathScene");
    }
}
```

---

## 7. Build & Target Specifications

* **Render Pipeline**: Universal Render Pipeline (URP 2D).
* **Frame Rate**: Locked 60 FPS.
* **Texture Compression**: ASTC.
* **Audio Compression**: Vorbis / AAC for music and ambient track; PCM / ADPCM for low-latency SFX.
* **Android Target**:
  * Minimum SDK: Android 8.0 (API 26).
  * Target SDK: Android 14+ (API 34).
  * Scripting Backend: `IL2CPP`.
  * Architecture: `ARM64`.
* **iOS Target**:
  * Minimum Version: iOS 13.0+.
  * Architecture: `ARM64`.
