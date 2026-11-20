using UnityEngine;

namespace Sightline
{
    internal sealed class ChalkLesson
    {
        internal enum Stage { Writing, ChalkDown, Looking }
        internal Stage Current { get; private set; }
        float remaining;
        float writingDuration;
        internal float Written => Current == Stage.Writing ? 1f - remaining/writingDuration : 1f;
        float standingWhileSeen;
        internal int Warnings { get; private set; }

        internal ChalkLesson() => BeginWriting();

        internal bool Tick(float delta, bool standing, out bool chalkCue)
        {
            chalkCue = false;
            if (Current == Stage.Looking)
            {
                standingWhileSeen = standing ? standingWhileSeen + delta : 0;
                if (standingWhileSeen >= .105f)
                {
                    Warnings++;
                    BeginWriting();
                    return true;
                }
            }

            remaining -= delta;
            if (remaining > 0) return false;

            switch (Current)
            {
                case Stage.Writing:
                    Current = Stage.ChalkDown;
                    remaining = Random.Range(.80f, 1.08f);
                    chalkCue = true;
                    break;
                case Stage.ChalkDown:
                    Current = Stage.Looking;
                    remaining = Random.Range(1.05f, 1.62f);
                    break;
                case Stage.Looking:
                    BeginWriting();
                    break;
            }
            return false;
        }

        void BeginWriting()
        {
            Current = Stage.Writing;
            writingDuration = remaining = Random.Range(2.65f, 5.45f);
            standingWhileSeen = 0f;
        }
    }
}
