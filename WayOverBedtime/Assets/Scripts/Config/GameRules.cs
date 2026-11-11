using System;
using UnityEngine;

namespace WayOverBedtime.Config
{
    [CreateAssetMenu(menuName = "Way Over Bedtime/Game Rules", fileName = "GameRules_standard-v4")]
    public sealed class GameRules : ScriptableObject
    {
        public string rulesVersion = "standard-v4";
        public string profileId = "standard-v4";
        public float postEncounterGraceSeconds = 4f;
        public NightDefinition[] nights = Array.Empty<NightDefinition>();
    }
}
