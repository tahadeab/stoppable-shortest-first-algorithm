# Preemptive SJF Process Scheduler

[![CodeQL](https://github.com/tahadeab/stoppable-shortest-first-algorithm/actions/workflows/codeql.yml/badge.svg)](https://github.com/tahadeab/stoppable-shortest-first-algorithm/actions/workflows/codeql.yml)

A dual-edition learning product for **Preemptive Shortest Job First**, also known as **Shortest Remaining Time First (SRTF)**. The repository contains two independent applications that implement the same deterministic scheduling rules:

- A **C# Windows Forms desktop application** for Windows.
- A **React + Vite web application** that runs the scheduler entirely in the browser.

The two editions share the same algorithmic contract, but they do not depend on one another. You can build, run, and deploy either edition separately.

## What the scheduler does

The scheduler accepts a process arrival time and CPU burst time. At every unit of time, it selects the ready process with the shortest remaining burst. A running process is preempted when a newly arrived process has a shorter remaining time.

Ties are resolved deterministically in this order:

1. Shortest remaining time.
2. Earlier arrival time.
3. Lower process ID.

The applications report Completion Time, Turnaround Time, Waiting Time, averages, and a consolidated CPU execution timeline.

```text
Turnaround Time = Completion Time - Arrival Time
Waiting Time    = Turnaround Time - Burst Time
```

## Repository structure

```text
.
├── sjf1.sln                         # C# desktop solution
├── sjf1/                            # Windows Forms application
│   ├── Form1.cs                     # Desktop UI and interaction
│   ├── Form1.Designer.cs            # Windows Forms layout
│   ├── Program.cs                   # Desktop entry point
│   └── Scheduling/
│       └── SjfScheduler.cs          # Independent C# scheduling engine
├── tests/
│   └── SchedulerSmokeTests.cs       # Smoke tests for the C# engine
├── web/                             # Independent browser application
│   ├── client/src/pages/Home.tsx    # Web scheduler interface and engine
│   ├── client/src/index.css         # Web visual system and responsive layout
│   ├── package.json                 # Web scripts and dependencies
│   └── README.md                    # Web-specific instructions
├── LICENSE
└── .gitignore
```

## Edition comparison

| Edition | Location | Runtime | Requires C# app? | Requires a backend? |
|---|---|---|---:|---:|
| Desktop | `sjf1.sln` and `sjf1/` | Windows Forms / .NET Framework 4.7.2 | No | No |
| Web | `web/` | React + Vite / modern browser | No | No |

The C# and web implementations are separate codebases. Changing or running one does not start, import, or communicate with the other.

## 1. Run the C# desktop application

### Requirements

Use **Windows** with one of the following development environments:

- Visual Studio 2019 or newer with the **.NET Framework 4.7.2 Developer Pack**.
- MSBuild with the .NET Framework 4.7.2 reference assemblies installed.

### Open and run with Visual Studio

Clone the repository, open the solution, and start the desktop project:

```bash
git clone https://github.com/tahadeab/Stoppable-shortest-first-algorithm.git
cd Stoppable-shortest-first-algorithm
```

Open `sjf1.sln` in Visual Studio. Select the `Release` configuration, choose the `sjf1` project as the startup project, build the solution, and press **Start**. In the application, add process rows, enter arrival and burst values, then select **Start Scheduling**.

### Build with MSBuild

From a Visual Studio Developer Command Prompt on Windows:

```powershell
msbuild sjf1.sln /t:Build /p:Configuration=Release
```

The compiled desktop output is generated under the usual `bin/Release` directory for the project.

### C# engine and smoke test

The scheduling logic is isolated in `sjf1/Scheduling/SjfScheduler.cs`, so it can be reviewed without the Windows Forms UI. The repository also includes `tests/SchedulerSmokeTests.cs` for a lightweight validation of preemption, idle CPU time, completion times, and averages.

On a machine with Mono, the smoke test can be executed as follows:

```bash
mkdir -p /tmp/sjf-test
mcs -langversion:7 -target:library \
  -out:/tmp/sjf-test/ProcessScheduler.Core.dll \
  sjf1/Scheduling/SjfScheduler.cs -r:System.Core.dll

mcs -langversion:7 \
  -out:/tmp/sjf-test/SchedulerSmokeTests.exe \
  tests/SchedulerSmokeTests.cs \
  -r:/tmp/sjf-test/ProcessScheduler.Core.dll \
  -r:System.Core.dll

MONO_PATH=/tmp/sjf-test mono /tmp/sjf-test/SchedulerSmokeTests.exe
```

A successful run prints:

```text
All scheduler smoke tests passed.
```

## 2. Run the web application

### Requirements

Install the following tools:

- Node.js 18 or newer.
- pnpm 9 or newer.
- A modern browser such as Chrome, Edge, Firefox, or Safari.

The web edition performs its calculation locally in the browser. It does not require the C# executable, .NET, an API, a database, or a running backend service.

### Start the web app in development mode

From the repository root:

```bash
cd web
pnpm install
pnpm dev
```

Open the local URL printed by Vite, usually `http://localhost:5173` or the port selected by the development environment.

The web interface lets you add and remove processes, edit arrival and burst times, run the schedule, inspect the CPU timeline, and review the calculated metrics. Invalid or incomplete rows are rejected before a calculation starts.

### Check and build the web app

```bash
cd web
pnpm check
pnpm build
```

`pnpm check` runs the TypeScript compiler without emitting files. `pnpm build` creates a production build with Vite and verifies that the static application can be packaged successfully.

To preview the production build locally:

```bash
cd web
pnpm preview
```

For web-specific notes, see [`web/README.md`](web/README.md).

## Verification example

Both editions use the following sample input:

| Process | Arrival | Burst |
|---|---:|---:|
| P1 | 0 | 8 |
| P2 | 1 | 4 |
| P3 | 2 | 2 |
| P4 | 4 | 1 |

The consolidated execution order is:

```text
P1 → P2 → P3 → P4 → P2 → P1
```

The expected completion times are `P1=15`, `P2=8`, `P3=4`, and `P4=5`. The expected average waiting time is `2.50`, and the expected average turnaround time is `6.25`.

## License

This project is distributed under the [MIT License](LICENSE).
