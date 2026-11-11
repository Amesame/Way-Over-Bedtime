using UnityEngine;

namespace WayOverBedtime.Config
{
    [CreateAssetMenu(menuName = "Way Over Bedtime/Threat Profile", fileName = "ThreatProfile_standard-v4")]
    public sealed class ThreatProfile : ScriptableObject
    {
        public string profileId = "standard-v4";
        public float motherLeadIn = 4f;
        public float motherInspection = 5f;
        public float fatherLeadIn = 4f;
        public float fatherInspection = 5f;
        public float fatherFakeDeparture = 1f;
        public float fatherRecheck = 3f;
        public float shadowLeadIn = 4f;
        public float shadowDefence = 6f;
        public float shadowHold = 2f;
        public float postEncounterGrace = 4f;
        public float[] motherApproach = { 12f, 10f, 15f, 11f };
        public float[] fatherApproach = { 20f, 24f, 18f, 22f };
        public float[] shadowApproach = { 14f, 12f, 18f, 16f };
    }
}
