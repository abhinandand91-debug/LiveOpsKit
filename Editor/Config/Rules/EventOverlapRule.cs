using System;
using System.Collections.Generic;
using System.Linq;

namespace LiveOpsKit.Editor
{
    // Two events of the same type running at once usually means a copy-paste date mistake.
    public class EventOverlapRule : ConfigRule
    {
        public override IEnumerable<ConfigIssue> Validate(LiveOpsConfig config, ConfigSettings settings, DateTime now)
        {
            var timed = config.events.Where(candidate => !string.IsNullOrEmpty(candidate.type) && candidate.StateAt(now) != EventState.Invalid).ToList();

            for (int firstIndex = 0; firstIndex < timed.Count; firstIndex++)
            {
                for (int secondIndex = firstIndex + 1; secondIndex < timed.Count; secondIndex++)
                {
                    if (timed[firstIndex].type == timed[secondIndex].type && Overlap(timed[firstIndex], timed[secondIndex]))
                    {
                        yield return ConfigIssue.Warning(Label(config, timed[secondIndex]), $"Overlaps '{Label(config, timed[firstIndex])}', which has the same type '{timed[firstIndex].type}'.");
                    }
                }
            }
        }

        static bool Overlap(LiveOpsEvent firstLiveOpsEvent, LiveOpsEvent secondLiveOpsEvent)
        {
            firstLiveOpsEvent.TryGetWindow(out var aStart, out var aEnd);
            secondLiveOpsEvent.TryGetWindow(out var bStart, out var bEnd);
            return aStart < bEnd && bStart < aEnd;
        }
    }
}
