using UnityEngine;
using WayOverBedtime.Core;

/// <summary>
/// Night 3 presentation adapter for the lane-v1 rule model.
/// The model ticks whenever the run is active and the in-game phone is powered on;
/// powering off/hiding the phone pauses it, while closing eyes or enemy checks do not.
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

        bool acceptsSimulation = !night.IsTerminal
            && !night.IsPaused
            && night.Phase != NightPhase.Menu
            && player.IsPhoneOn();

        if (acceptsSimulation)
        {
            Model.Tick(Time.deltaTime);
        }

        UpdateView(acceptsSimulation);
        if (Model.Lost && !night.IsTerminal)
        {
            night.ReportMinigameCollision();
        }
    }

    public bool TryMove(int direction)
    {
        return Model != null && Model.TryMove(direction);
    }

    private void UpdateView(bool advancing)
    {
        if (panda != null)
        {
            panda.transform.localPosition = Vector3.MoveTowards(panda.transform.localPosition, LanePosition(Model.CurrentLane),
                advancing ? Time.deltaTime * Mathf.Abs(lanePositions[1].x-lanePositions[0].x) / .12f : 0);
            panda.sprite = Mathf.FloorToInt(Model.SimulationTime / 0.21f) % 2 == 0 ? pandaFrameA : pandaFrameB;
        }

        if (obstacle != null)
        {
            float timeToRow = Mathf.Max(0f, Model.NextRowTime - Model.SimulationTime);
            float progress = 1f - Mathf.Clamp01(timeToRow / LaneRunnerModel.RowInterval);
            Vector3 position = LanePosition(Model.BlockedLane);
            position.y = Mathf.Lerp(obstacleStartY, obstacleEndY, progress);
            obstacle.transform.localPosition = position;
            obstacle.enabled = progress > 0.01f;
        }
    }

    private Vector3 LanePosition(Lane lane)
    {
        int index = Mathf.Clamp((int)lane, 0, lanePositions.Length - 1);
        return lanePositions.Length > index ? lanePositions[index] : Vector3.zero;
    }
}
