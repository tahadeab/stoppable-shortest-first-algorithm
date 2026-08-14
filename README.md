# Preemptive SJF Process Scheduler

A focused Windows Forms application for learning, validating, and visualizing **Preemptive Shortest Job First (SJF)** process scheduling. The project separates the scheduling engine from the user interface so that the algorithm can be reviewed and tested independently.

## Product overview

The application accepts a process arrival time and CPU burst time, calculates the schedule using the shortest remaining processing time, and presents completion time, turnaround time, waiting time, averages, and a compact execution timeline. The implementation is deterministic: equal remaining times are resolved by arrival time and then process ID.

> **Terminology:** Preemptive SJF is also commonly called **Shortest Remaining Time First (SRTF)**. A running process may be interrupted when a newly arrived process has a shorter remaining time.

## Highlights

| Area | Product behavior |
|---|---|
| Input validation | Arrival time must be zero or greater; burst time must be greater than zero. |
| Scheduling engine | Pure C# engine with no UI dependencies, deterministic tie-breaking, and idle CPU segments. |
| Results | Completion Time (CT), Turnaround Time (TAT), Waiting Time (WT), and averages. |
| Timeline | Consolidated segments such as `P1[0-2]`, `P2[2-5]`, and `Idle[5-7]`. |
| Responsiveness | The calculation runs asynchronously so the form remains responsive. |

## Requirements

The desktop application targets **.NET Framework 4.7.2** and Windows Forms. Use Windows with Visual Studio 2019 or newer, including the **.NET Framework 4.7.2 Developer Pack**. The repository can be opened through `sjf1.sln`.

## Run locally

```bash
git clone https://github.com/tahadeab/Stoppable-shortest-first-algorithm.git
cd Stoppable-shortest-first-algorithm
```

Open `sjf1.sln` in Visual Studio, select `Release`, build the solution, and run the `sjf1` project. Enter one process at a time, then select **Start Scheduling** to calculate the results.

## Algorithm contract

The engine is available in `sjf1/Scheduling/SjfScheduler.cs`:

```csharp
var result = SjfPreemptiveScheduler.Schedule(processes);
```

Each process must have a positive identifier, a non-negative arrival time, and a positive burst time. The returned result contains an immutable process view, a consolidated timeline, average waiting time, and average turnaround time.

The metrics follow these standard formulas:

```text
Turnaround Time = Completion Time - Arrival Time
Waiting Time    = Turnaround Time - Burst Time
```

## Verification scenario

For the input below, the consolidated execution order is `P1`, `P2`, `P3`, `P4`, `P2`, and `P1`. The scheduling engine is designed to preserve the exact completion and metric values for this scenario.

| Process | Arrival | Burst |
|---|---:|---:|
| P1 | 0 | 8 |
| P2 | 1 | 4 |
| P3 | 2 | 2 |
| P4 | 4 | 1 |

The expected completion times are P1=15, P2=8, P3=4, and P4=5. The average waiting time is 2.50 and the average turnaround time is 6.25. On Windows, the solution builds in Release mode through Visual Studio or MSBuild.

## Project structure

```text
sjf1.sln
├── sjf1/
│   ├── Form1.cs                         # Product UI and user interaction
│   ├── Form1.Designer.cs                # Windows Forms layout
│   ├── Scheduling/SjfScheduler.cs       # Pure scheduling domain engine
│   └── Program.cs                        # Application entry point
└── LICENSE
```

## License

This project is distributed under the MIT License. See [LICENSE](LICENSE).

## Web edition

The repository now includes a separate browser application under [`web/`](web/). It is a React + Vite interface that runs the SJF calculation locally in the browser and has no dependency on the C# Windows Forms application, its executable, or a backend service.

```bash
cd web
pnpm install
pnpm dev
```

The desktop and web editions share the same scheduling rules but remain independent build targets:

| Edition | Location | Runtime | Dependency relationship |
|---|---|---|---|
| Desktop | `sjf1.sln` | Windows Forms / .NET Framework 4.7.2 | Standalone C# application |
| Web | `web/` | React + Vite / browser | Standalone client-side application |

See [`web/README.md`](web/README.md) for the full web workflow.
