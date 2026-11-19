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

    public JumpingPandaModel Model { get; private set; }
    public bool Won => Model != null && Model.Won;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Model = new JumpingPandaModel();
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
            float interval = JumpingPandaModel.ObstacleInterval;
            float t = 1 - Mathf.Clamp01((Model.NextObstacleTime - Model.SimulationTime) / interval);
            obstacle.transform.localPosition = Vector3.Lerp(obstacleStartPosition, obstacleEndPosition, t);
        }
    }
}
