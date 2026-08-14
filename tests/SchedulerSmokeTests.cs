using System;
using System.Linq;
using ProcessScheduler.Scheduling;

namespace SchedulerSmokeTests
{
    internal static class Program
    {
        private static void Main()
        {
            var result = SjfPreemptiveScheduler.Schedule(new[]
            {
                new SchedulingProcess(1, 0, 8),
                new SchedulingProcess(2, 1, 4),
                new SchedulingProcess(3, 2, 2),
                new SchedulingProcess(4, 4, 1)
            });

            AssertEqual(15, result.Processes.Single(p => p.Id == 1).CompletionTime, "P1 completion");
            AssertEqual(8, result.Processes.Single(p => p.Id == 2).CompletionTime, "P2 completion");
            AssertEqual(4, result.Processes.Single(p => p.Id == 3).CompletionTime, "P3 completion");
            AssertEqual(5, result.Processes.Single(p => p.Id == 4).CompletionTime, "P4 completion");
            AssertEqual(2.5, result.AverageWaitingTime, "average waiting time");
            AssertEqual(6.25, result.AverageTurnaroundTime, "average turnaround time");

            var idle = SjfPreemptiveScheduler.Schedule(new[] { new SchedulingProcess(1, 3, 2) });
            if (!idle.Timeline.Any(s => s.IsIdle && s.StartTime == 0 && s.EndTime == 3))
                throw new InvalidOperationException("Idle CPU segment was not recorded.");

            Console.WriteLine("All scheduler smoke tests passed.");
        }

        private static void AssertEqual(double expected, double actual, string name)
        {
            if (Math.Abs(expected - actual) > 0.0001)
                throw new InvalidOperationException(name + ": expected " + expected + ", got " + actual);
        }

        private static void AssertEqual(int expected, int actual, string name)
        {
            if (expected != actual)
                throw new InvalidOperationException(name + ": expected " + expected + ", got " + actual);
        }
    }
}
