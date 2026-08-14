# SJF Web Workbench

This folder contains an independent browser implementation of the Preemptive Shortest Job First (SRTF) scheduler. It does not import, call, or depend on the C# Windows Forms application in the parent project.

## Run locally

From this folder:

```bash
pnpm install
pnpm dev
```

Open the local Vite URL shown in the terminal. The calculation is performed entirely in the browser; no API, database, or C# process is required.

## Build

```bash
pnpm check
pnpm build
```

The web UI intentionally mirrors the domain rules of `sjf1/Scheduling/SjfScheduler.cs`: shortest remaining burst first, then arrival time and process ID for deterministic ties. The two implementations are maintained as separate applications and can be built, started, and deployed independently.
