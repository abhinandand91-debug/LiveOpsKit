using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace LiveOpsKit.Editor
{
    public static class ReleaseCheckRunner
    {
        public static List<CheckResult> RunAll(ReleaseSettings settings)
        {
            var results = new List<CheckResult>();
            foreach (var check in CreateChecks())
            {
                results.AddRange(RunSafely(check, settings));
            }

            return results;
        }

        public static bool HasErrors(IEnumerable<CheckResult> results) =>
            results.Any(result => result.Severity == Severity.Error);

        static IEnumerable<ReleaseCheck> CreateChecks() =>
            TypeCache.GetTypesDerivedFrom<ReleaseCheck>()
                .Where(checkType => !checkType.IsAbstract)
                .Select(checkType => (ReleaseCheck)Activator.CreateInstance(checkType))
                .OrderBy(releaseCheck => releaseCheck.Name);

        static List<CheckResult> RunSafely(ReleaseCheck check, ReleaseSettings settings)
        {
            List<CheckResult> results;
            try
            {
                results = check.Run(settings).ToList();
            }
            catch (Exception exception)
            {
                // A broken check should be visible, never silently skipped.
                results = new List<CheckResult> { CheckResult.Error($"Check crashed: {exception.Message}") };
            }

            foreach (var result in results)
            {
                result.Check = check.Name;
            }

            return results;
        }
    }
}
