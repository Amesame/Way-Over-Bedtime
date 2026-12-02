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

    private SpriteRenderer exitingObstacle;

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

        bool acceptsSimulation = !night.IsTerminal
            && (night.Phase == NightPhase.Playing || night.Phase == NightPhase.MusicLeadIn)
            && player.IsPhoneOn()
            && player.GetEyesOpenValue() > 0.1f;

        if (acceptsSimulation)
        {
            Model.Tick(Time.deltaTime);
        }

        UpdateView();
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
        if (panda != null)
        {
            panda.sprite = Model.IsJumping ? airborneSprite : groundedSprite;
            float t = Model.IsJumping ? Mathf.Clamp01(Model.JumpElapsed / JumpingPandaModel.JumpDuration) : 0;
            panda.transform.localPosition = Vector3.Lerp(pandaGroundPosition, pandaAirPosition, 4 * t * (1 - t));
        }

        if (obstacle != null)
        {
            EnsureExitingObstacle();

            float interval = JumpingPandaModel.ObstacleInterval;
            Vector3 crossPosition = new Vector3(pandaGroundPosition.x, obstacleStartPosition.y, obstacleStartPosition.z);

            if (Model.Won)
            {
                obstacle.enabled = false;
            }
            else
            {
                obstacle.enabled = true;
                float t = 1f - Mathf.Clamp01((Model.NextObstacleTime - Model.SimulationTime) / interval);
                obstacle.transform.localPosition = Vector3.Lerp(obstacleStartPosition, crossPosition, t);
            }

            if (exitingObstacle != null)
            {
                if (Model.Score > 0)
                {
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
