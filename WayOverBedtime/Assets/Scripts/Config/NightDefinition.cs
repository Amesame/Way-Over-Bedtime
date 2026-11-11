using UnityEngine;

namespace WayOverBedtime.Config
{
    [CreateAssetMenu(menuName = "Way Over Bedtime/Night Definition", fileName = "NightDefinition")]
    public sealed class NightDefinition : ScriptableObject
    {
        public int nightId = 1;
        public string title = "";
        public Core.MinigameId minigame = Core.MinigameId.FightPanda;
        public int objective = 60;
        public string courseId = "";
        public bool mother = true;
        public bool father;
        public bool shadow;
    }
}
