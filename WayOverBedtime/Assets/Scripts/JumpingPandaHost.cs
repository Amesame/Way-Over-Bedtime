using UnityEngine;
using WayOverBedtime.Core;

/// <summary>
/// Night 2 presentation adapter for the Jumping Panda rule model.
/// The model ticks only while the phone is out, eyes are open and the run phase
/// is Playing or MusicLeadIn; hidden/paused/threat states freeze the same state.
/// </summary>
public sealed class JumpingPandaHost : MonoBehaviour
{
    public static JumpingPandaHost Instance { get; private set; }

    [SerializeField] private SpriteRenderer panda;
    [SerializeField] private SpriteRenderer obstacle;
    [SerializeField] private Sprite groundedSprite;
    [SerializeField] private Sprite airborneSprite;
    [SerializeField] private Vector3 pandaGroundPosition;
    [SerializeField] private Vector3 pandaAirPosition;
    [SerializeField] private Vector3 obstacleStartPosition;
    [SerializeField] private Vector3 obstacleEndPosition;

    [SerializeField] private Sprite[] runFrames;
    [SerializeField] private Sprite risingSprite, fallingSprite, landingSprite;
    [SerializeField] private SpriteRenderer groundShadow;
    public SpriteSequence runSequence = new SpriteSequence();
    public SpriteSequence flightSequence = new SpriteSequence();
    public SpriteSequence landingSequence = new SpriteSequence();
    public Sprite[] obstacleVariants = System.Array.Empty<Sprite>();
    private SpriteRenderer exitingObstacle;
    private PandaVisualRig visual;
    private float landingRemaining;
    private Vector3 shadowScale;

    private void Start()
    {
        if (panda != null) visual = new PandaVisualRig(panda);
        if (groundShadow != null) shadowScale = groundShadow.transform.localScale;
        UpdateView();
    }

    public JumpingPandaModel Model { get; private set; }
    public bool Won => Model != null && Model.Won;
    public SpriteRenderer ExitingObstacle => exitingObstacle;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Model = new JumpingPandaModel();
        EnsureExitingObstacle();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        NightController night = NightController.Instance;
        PlayerScript player = PlayerScript.Instance;
        if (night == null || player == null || Model == null)
        {
            return;
        }

        bool acceptsSimulation = PandaPresentation.CanAdvance(night, player) && !Model.IsTerminal;
        if (acceptsSimulation)
        {
            bool wasJumping = Model.IsJumping;
            float before = Model.SimulationTime;
            Model.Tick(Time.deltaTime);
            float elapsed = Model.SimulationTime - before;
            landingRemaining = Mathf.Max(0, landingRemaining - elapsed);
            if (wasJumping && !Model.IsJumping) landingRemaining = .14f;
            UpdateView();
        }

        if (Model.Lost && !night.IsTerminal)
        {
            night.ReportMinigameCollision();
        }
    }

    public bool TryJump()
    {
        return Model != null && Model.TryJump();
    }

    

    private void UpdateView()
    {
        if (panda != null && visual != null)
        {
            float t = Model.IsJumping ? Mathf.Clamp01(Model.JumpElapsed / JumpingPandaModel.JumpDuration) : 0;
            float arc = 4f * t * (1f - t);
            Sprite pose = PandaPresentation.Frame(runFrames, Model.SimulationTime, .105f, groundedSprite);
            pose = runSequence.Sample(Model.SimulationTime, pose);
            if (Model.IsJumping)
                pose = flightSequence.Sample(t * flightSequence.Duration,
                    t < .5f ? (risingSprite != null ? risingSprite : airborneSprite) : (fallingSprite != null ? fallingSprite : airborneSprite), false);
            else if (landingRemaining > 0 && landingSprite != null)
                pose = landingSequence.Sample((1 - landingRemaining / .14f) * landingSequence.Duration, landingSprite, false);
            if (pose != null) panda.sprite = pose;
            visual.Anchor.localPosition = Vector3.Lerp(pandaGroundPosition, pandaAirPosition, arc);
            float step = Mathf.Sin(Model.SimulationTime * Mathf.PI * 2f / .42f);
            float squash = landingRemaining / .14f;
            float stretch = Model.IsJumping ? Mathf.Sin(t * Mathf.PI * 2f) * .055f : -squash * .12f;
            float bob = Model.IsJumping || landingRemaining > 0 ? 0 : Mathf.Abs(step) * visual.Height * .018f;
            visual.Pose(UiRoot.ReducedMotion ? Vector3.zero : Vector3.up * bob,
                UiRoot.ReducedMotion ? 1 : 1 - stretch * .5f,
                UiRoot.ReducedMotion ? 1 : 1 + stretch,
                UiRoot.ReducedMotion ? 0 : (Model.IsJumping ? -Mathf.Sin(t * Mathf.PI * 2f) * 3f : step * 1.5f));
            if (groundShadow != null)
            {
                groundShadow.transform.localScale = shadowScale * Mathf.Lerp(1f, .65f, arc);
                Color color = groundShadow.color;
                color.a = Mathf.Lerp(.32f, .13f, arc);
                groundShadow.color = color;
            }
        }

        if (obstacle != null)
        {
            EnsureExitingObstacle();

            float interval = JumpingPandaModel.ObstacleInterval;
            // The scheduled rule crossing is at Panda, not beyond the left edge.
            Vector3 crossPosition = obstacleEndPosition;
            crossPosition.x = pandaGroundPosition.x;

            if (Model.Won)
            {
                obstacle.enabled = false;
            }
            else
            {
                if (obstacleVariants.Length > 0) obstacle.sprite = obstacleVariants[Model.Score % obstacleVariants.Length];
                obstacle.enabled = true;
                float t = 1f - Mathf.Clamp01((Model.NextObstacleTime - Model.SimulationTime) / interval);
                obstacle.transform.localPosition = Vector3.Lerp(obstacleStartPosition, crossPosition, t);
            }

            if (exitingObstacle != null)
            {
                if (Model.Score > 0)
                {
                    if (obstacleVariants.Length > 0) exitingObstacle.sprite = obstacleVariants[(Model.Score - 1) % obstacleVariants.Length];
                    float lastCrossTime = JumpingPandaModel.FirstObstacleTime + (Model.Score - 1) * interval;
                    float elapsedSincePass = Model.SimulationTime - lastCrossTime;
                    Vector3 velocity = (crossPosition - obstacleStartPosition) / interval;
                    Vector3 exitingPosition = crossPosition + velocity * elapsedSincePass;
                    float exitX = GetObstacleExitX(crossPosition);
                    bool visible = elapsedSincePass >= 0f
                        && (velocity.x <= 0f ? exitingPosition.x > exitX : exitingPosition.x < exitX);

                    exitingObstacle.enabled = visible;
                    if (visible)
                    {
                        exitingObstacle.transform.localPosition = exitingPosition;
                    }
                }
                else
                {
                    exitingObstacle.enabled = false;
                }
            }
        }
    }

    private void EnsureExitingObstacle()
    {
        if (exitingObstacle != null || obstacle == null)
        {
            return;
        }

        exitingObstacle = Instantiate(obstacle, obstacle.transform.parent);
        exitingObstacle.name = obstacle.name + "Exiting";
        exitingObstacle.transform.localPosition = obstacleStartPosition;
        exitingObstacle.transform.localRotation = obstacle.transform.localRotation;
        exitingObstacle.transform.localScale = obstacle.transform.localScale;
        exitingObstacle.enabled = false;
    }

    private float GetObstacleExitX(Vector3 crossPosition)
    {
        PhoneScreenSurface surface = obstacle.transform.parent != null
            ? obstacle.transform.parent.GetComponent<PhoneScreenSurface>()
            : null;
        if (surface != null)
        {
            float halfWidth = obstacle.sprite != null
                ? obstacle.sprite.bounds.extents.x * Mathf.Abs(obstacle.transform.localScale.x)
                : 0f;
            float leftExit = surface.center.x - surface.size.x * 0.5f - halfWidth;
            float rightExit = surface.center.x + surface.size.x * 0.5f + halfWidth;
            return obstacleStartPosition.x >= crossPosition.x ? leftExit : rightExit;
        }

        return obstacleEndPosition.x;
    }
}
