using System;

namespace WayOverBedtime.Core
{
    public enum RunMode { Standard, Practice }
    public enum PracticeStep { RaisePhone, HidePhone, CloseEyes, Minigame, Mother, Father, Shadow, Complete }

    /// <summary>Practice progress has no campaign or networking dependencies.</summary>
    public sealed class PracticeLesson
    {
        public int Night { get; }
        public PracticeStep Step { get; private set; } = PracticeStep.RaisePhone;
        public int Goal => Night == 1 ? 10 : 8;
        public int Attempts { get; private set; }
        public bool Complete => Step == PracticeStep.Complete;
        public PracticeLesson(int night) { Night = Math.Max(1, Math.Min(3, night)); }
        public bool Observe(bool phoneVisible, bool eyesClosed, int score)
        {
            bool passed = Step == PracticeStep.RaisePhone ? phoneVisible
                : Step == PracticeStep.HidePhone ? !phoneVisible
                : Step == PracticeStep.CloseEyes ? eyesClosed && !phoneVisible
                : Step == PracticeStep.Minigame && score >= Goal;
            if (passed) Advance();
            return passed;
        }
        public void EncounterFinished(ThreatKind kind, bool survived)
        {
            var expected = Step == PracticeStep.Mother ? ThreatKind.Mother
                : Step == PracticeStep.Father ? ThreatKind.Father : ThreatKind.Shadow;
            if (Step < PracticeStep.Mother || Step > PracticeStep.Shadow || kind != expected) return;
            if (survived) Advance(); else Retry();
        }
        public void Retry() { Attempts++; }
        private void Advance()
        {
            if (Complete) return;
            Step++;
            if (Step == PracticeStep.Father && Night == 1 || Step == PracticeStep.Shadow && Night == 2)
                Step = PracticeStep.Complete;
        }
    }
}
