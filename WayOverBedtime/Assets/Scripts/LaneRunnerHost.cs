using UnityEngine;
using WayOverBedtime.Core;

/// <summary>
/// Night 3 presentation adapter for the lane-v1 rule model. The model only
/// advances while the phone is out, eyes are open and no threat/pause is active.
/// </summary>
public sealed class LaneRunnerHost : MonoBehaviour
{
    public static LaneRunnerHost Instance { get; private set; }

    [SerializeField] private SpriteRenderer panda;
    [SerializeField] private SpriteRenderer obstacle;
    [SerializeField] private Sprite pandaFrameA;
    [SerializeField] private Sprite pandaFrameB;
    [SerializeField] private Vector3[] lanePositions = new Vector3[3];
    [SerializeField] private float obstacleStartY = 3f;
    [SerializeField] private float obstacleEndY = -2f;

    [SerializeField] private Sprite[] runFrames;
    [SerializeField] private SpriteRenderer groundShadow;
    private PandaVisualRig visual;
    private PandaLaneTransition transition;
    private Lane displayedLane;
    private Vector3 obstacleScale;

    private void Start()
    {
        if (panda != null) visual = new PandaVisualRig(panda);
        if (obstacle != null) obstacleScale = obstacle.transform.localScale;
        displayedLane = Model.CurrentLane;
        transition = new PandaLaneTransition(LanePosition(displayedLane));
        UpdateView();
    }

    public LaneRunnerModel Model { get; private set; }
    public bool Won => Model != null && Model.Won;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Model = new LaneRunnerModel();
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
            if (transition != null)
            {
                if (displayedLane != Model.CurrentLane)
                {
                    displayedLane = Model.CurrentLane;
                    transition.Begin(LanePosition(displayedLane));
                }
                // Snap the visible lane BEFORE Tick can evaluate this row.
                transition.Advance(Time.deltaTime, Model.SimulationTime + Time.deltaTime >= Model.NextRowTime);
                if (visual != null) visual.Anchor.localPosition = transition.Position;
            }
            Model.Tick(Time.deltaTime);
            UpdateView();
        }

        if (Model.Lost && !night.IsTerminal)
        {
            night.ReportMinigameCollision();
        }
    }

    public bool TryMove(int direction)
    {
        return Model != null && Model.TryMove(direction);
    }

    private void UpdateView()
    {
        if (panda != null && visual != null && transition != null)
        {
            visual.Anchor.localPosition = transition.Position;
            Sprite fallback = Mathf.FloorToInt(Model.SimulationTime / .21f) % 2 == 0 ? pandaFrameA : pandaFrameB;
            Sprite pose = PandaPresentation.Frame(runFrames, Model.SimulationTime, .105f, fallback);
            if (pose != null) panda.sprite = pose;
            float step = Mathf.Sin(Model.SimulationTime * Mathf.PI * 2f / .42f);
            visual.Pose(UiRoot.ReducedMotion ? Vector3.zero : Vector3.up * Mathf.Abs(step) * visual.Height * .015f,
                UiRoot.ReducedMotion ? 1 : 1 + Mathf.Abs(step) * .015f,
                UiRoot.ReducedMotion ? 1 : 1 - Mathf.Abs(step) * .02f,
                UiRoot.ReducedMotion ? 0 : transition.Lean + step * 1.5f);
            if (groundShadow != null) groundShadow.transform.localPosition = transition.Position;
        }

        if (obstacle != null)
        {
            float timeToRow = Mathf.Max(0f, Model.NextRowTime - Model.SimulationTime);
            float progress = 1f - Mathf.Clamp01(timeToRow / LaneRunnerModel.RowInterval);
            Vector3 position = LanePosition(Model.BlockedLane);
            position.y = Mathf.Lerp(obstacleStartY, obstacleEndY, progress);
            obstacle.transform.localPosition = position;
            obstacle.transform.localScale = obstacleScale * Mathf.Lerp(.55f, 1f, progress);
            obstacle.enabled = progress > 0.01f;
        }
    }

    private Vector3 LanePosition(Lane lane)
    {
        if (lanePositions == null || lanePositions.Length == 0) return Vector3.zero;
        int index = Mathf.Clamp((int)lane, 0, lanePositions.Length - 1);
        return lanePositions.Length > index ? lanePositions[index] : Vector3.zero;
    }
}
