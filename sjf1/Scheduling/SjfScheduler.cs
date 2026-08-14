using System;
using System.Collections.Generic;
using System.Linq;

namespace ProcessScheduler.Scheduling
{
    public sealed class SchedulingProcess
    {
        public int Id { get; private set; }
        public int ArrivalTime { get; private set; }
        public int BurstTime { get; private set; }
        public int CompletionTime { get; internal set; }
        public int TurnaroundTime { get { return CompletionTime - ArrivalTime; } }
        public int WaitingTime { get { return TurnaroundTime - BurstTime; } }

        public SchedulingProcess(int id, int arrivalTime, int burstTime)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException("id");
            if (arrivalTime < 0) throw new ArgumentOutOfRangeException("arrivalTime");
            if (burstTime <= 0) throw new ArgumentOutOfRangeException("burstTime");
            Id = id;
            ArrivalTime = arrivalTime;
            BurstTime = burstTime;
        }
    }

    public sealed class ExecutionSegment
    {
        public int ProcessId { get; private set; }
        public int StartTime { get; private set; }
        public int EndTime { get; private set; }
        public int Duration { get { return EndTime - StartTime; } }
        public bool IsIdle { get { return ProcessId == 0; } }

        public ExecutionSegment(int processId, int startTime, int endTime)
        {
            ProcessId = processId;
            StartTime = startTime;
            EndTime = endTime;
        }
    }

    public sealed class SchedulingResult
    {
        public IReadOnlyList<SchedulingProcess> Processes { get; private set; }
        public IReadOnlyList<ExecutionSegment> Timeline { get; private set; }
        public double AverageWaitingTime { get; private set; }
        public double AverageTurnaroundTime { get; private set; }

        internal SchedulingResult(IList<SchedulingProcess> processes, IList<ExecutionSegment> timeline)
        {
            Processes = new List<SchedulingProcess>(processes).AsReadOnly();
            Timeline = new List<ExecutionSegment>(timeline).AsReadOnly();
            AverageWaitingTime = processes.Count == 0 ? 0 : processes.Average(p => p.WaitingTime);
            AverageTurnaroundTime = processes.Count == 0 ? 0 : processes.Average(p => p.TurnaroundTime);
        }
    }

    public static class SjfPreemptiveScheduler
    {
        public static SchedulingResult Schedule(IEnumerable<SchedulingProcess> input)
        {
            if (input == null) throw new ArgumentNullException("input");
            var processes = input.OrderBy(p => p.ArrivalTime).ThenBy(p => p.Id).ToList();
            if (processes.Count == 0) return new SchedulingResult(processes, new List<ExecutionSegment>());

            var remaining = processes.ToDictionary(p => p.Id, p => p.BurstTime);
            var timeline = new List<ExecutionSegment>();
            int time = 0;
            int completed = 0;

            while (completed < processes.Count)
            {
                var next = processes
                    .Where(p => p.ArrivalTime <= time && remaining[p.Id] > 0)
                    .OrderBy(p => remaining[p.Id])
                    .ThenBy(p => p.ArrivalTime)
                    .ThenBy(p => p.Id)
                    .FirstOrDefault();

                if (next == null)
                {
                    var nextArrival = processes.Where(p => remaining[p.Id] > 0).Min(p => p.ArrivalTime);
                    AddSegment(timeline, 0, time, nextArrival);
                    time = nextArrival;
                    continue;
                }

                AddSegment(timeline, next.Id, time, time + 1);
                remaining[next.Id]--;
                time++;
                if (remaining[next.Id] == 0)
                {
                    next.CompletionTime = time;
                    completed++;
                }
            }

            return new SchedulingResult(processes, timeline);
        }

        private static void AddSegment(IList<ExecutionSegment> timeline, int processId, int start, int end)
        {
            if (end <= start) return;
            if (timeline.Count > 0)
            {
                var previous = timeline[timeline.Count - 1];
                if (previous.ProcessId == processId && previous.EndTime == start)
                {
                    timeline[timeline.Count - 1] = new ExecutionSegment(processId, previous.StartTime, end);
                    return;
                }
            }
            timeline.Add(new ExecutionSegment(processId, start, end));
        }
    }
}
