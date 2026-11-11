using System;

namespace WayOverBedtime.Core
{
    public enum ThreatKind
    {
        Mother,
        Father,
        Shadow
    }

    /// <summary>One repeating approach list for a single enemy.</summary>
    public sealed class ThreatClock
    {
        private readonly float[] approach;

        public ThreatKind Kind { get; }
        public int Index { get; private set; }
        public float Remaining { get; private set; }

        public ThreatClock(ThreatKind kind, float[] approachSeconds)
        {
            if (approachSeconds == null || approachSeconds.Length == 0)
            {
                throw new ArgumentException("Approach list must not be empty.", nameof(approachSeconds));
            }

            Kind = kind;
            approach = (float[])approachSeconds.Clone();
            Reset();
        }

        public void Reset()
        {
            Index = 0;
            Remaining = approach[0];
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f)
            {
                return;
            }

            Remaining -= deltaSeconds;
        }

        public bool IsDue => Remaining <= 0f;

        public void Advance()
        {
            Index = (Index + 1) % approach.Length;
            Remaining = approach[Index];
        }
    }

    /// <summary>
    /// standard-v4 independent approach clocks. Clocks advance only while the
    /// caller allows (Playing, no threat, outside grace); the earliest due wins
    /// with ties ordered Mother, Father, Shadow. Only the resolved clock advances.
    /// </summary>
    public sealed class ThreatScheduler
    {
        public const float PostEncounterGraceSeconds = 4f;

        public ThreatClock Mother { get; }
        public ThreatClock Father { get; }
        public ThreatClock Shadow { get; }
        public float GraceRemaining { get; private set; }
        public ThreatKind? ActiveThreat { get; private set; }

        public ThreatScheduler(int nightId)
            : this(
                nightId,
                new[] { 12f, 10f, 15f, 11f },
                nightId >= 2 ? new[] { 20f, 24f, 18f, 22f } : null,
                nightId >= 3 ? new[] { 14f, 12f, 18f, 16f } : null)
        {
        }

        public ThreatScheduler(int nightId, float[] mother, float[] father, float[] shadow)
        {
            Mother = mother != null ? new ThreatClock(ThreatKind.Mother, mother) : null;
            Father = father != null ? new ThreatClock(ThreatKind.Father, father) : null;
            Shadow = shadow != null ? new ThreatClock(ThreatKind.Shadow, shadow) : null;
        }

        public void Reset()
        {
            Mother?.Reset();
            Father?.Reset();
            Shadow?.Reset();
            GraceRemaining = 0f;
            ActiveThreat = null;
        }

        public void Tick(float deltaSeconds)
        {
            if (ActiveThreat.HasValue || deltaSeconds <= 0f)
            {
                return;
            }

            if (GraceRemaining > 0f)
            {
                GraceRemaining = Math.Max(0f, GraceRemaining - deltaSeconds);
                return;
            }

            Mother?.Tick(deltaSeconds);
            Father?.Tick(deltaSeconds);
            Shadow?.Tick(deltaSeconds);
        }

        public ThreatKind? PickDue()
        {
            if (ActiveThreat.HasValue || GraceRemaining > 0f)
            {
                return null;
            }

            float best = float.MaxValue;
            ThreatKind? selected = null;
            Consider(Mother, ThreatKind.Mother, ref selected, ref best);
            Consider(Father, ThreatKind.Father, ref selected, ref best);
            Consider(Shadow, ThreatKind.Shadow, ref selected, ref best);
            return selected;
        }

        public void BeginEncounter(ThreatKind kind)
        {
            ActiveThreat = kind;
        }

        public void EndEncounter(bool survived)
        {
            if (!ActiveThreat.HasValue)
            {
                return;
            }

            ThreatKind kind = ActiveThreat.Value;
            ActiveThreat = null;
            if (!survived)
            {
                return;
            }

            GraceRemaining = PostEncounterGraceSeconds;
            ClockFor(kind)?.Advance();
        }

        private static void Consider(ThreatClock clock, ThreatKind kind, ref ThreatKind? selected, ref float best)
        {
            if (clock != null && clock.IsDue && clock.Remaining < best)
            {
                selected = kind;
                best = clock.Remaining;
            }
        }

        private ThreatClock ClockFor(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Mother: return Mother;
                case ThreatKind.Father: return Father;
                case ThreatKind.Shadow: return Shadow;
                default: return null;
            }
        }
    }
}
