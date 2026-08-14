/* Design philosophy: Editorial Control Room — asymmetric worksheet layout, warm paper surface, vermilion actions, teal execution signal, and tabular proof. */
import { useMemo, useState, type CSSProperties } from "react";
import { ArrowRight, CircleHelp, Play, RotateCcw, Trash2, Plus, Activity, Clock3, Sigma } from "lucide-react";

type ProcessInput = { id: number; arrival: string; burst: string };
type Process = { id: number; arrival: number; burst: number; completion: number; turnaround: number; waiting: number };
type Segment = { id: number; start: number; end: number };

const initialProcesses: ProcessInput[] = [
  { id: 1, arrival: "0", burst: "8" },
  { id: 2, arrival: "1", burst: "4" },
  { id: 3, arrival: "2", burst: "2" },
  { id: 4, arrival: "4", burst: "1" },
];

function schedule(input: ProcessInput[]) {
  const processes = input.map((p) => ({ id: p.id, arrival: Number(p.arrival), burst: Number(p.burst), remaining: Number(p.burst), completion: 0 }));
  const timeline: Segment[] = [];
  let time = 0;
  let completed = 0;
  while (completed < processes.length) {
    const ready = processes
      .filter((p) => p.arrival <= time && p.remaining > 0)
      .sort((a, b) => a.remaining - b.remaining || a.arrival - b.arrival || a.id - b.id);
    if (!ready.length) {
      const next = Math.min(...processes.filter((p) => p.remaining > 0).map((p) => p.arrival));
      mergeSegment(timeline, 0, time, next);
      time = next;
      continue;
    }
    const current = ready[0];
    mergeSegment(timeline, current.id, time, time + 1);
    current.remaining -= 1;
    time += 1;
    if (current.remaining === 0) {
      current.completion = time;
      completed += 1;
    }
  }
  const result: Process[] = processes.map((p) => ({
    id: p.id,
    arrival: p.arrival,
    burst: p.burst,
    completion: p.completion,
    turnaround: p.completion - p.arrival,
    waiting: p.completion - p.arrival - p.burst,
  }));
  return { processes: result, timeline, avgWaiting: result.reduce((sum, p) => sum + p.waiting, 0) / result.length, avgTurnaround: result.reduce((sum, p) => sum + p.turnaround, 0) / result.length };
}

function mergeSegment(timeline: Segment[], id: number, start: number, end: number) {
  const previous = timeline[timeline.length - 1];
  if (previous && previous.id === id && previous.end === start) previous.end = end;
  else timeline.push({ id, start, end });
}

export default function Home() {
  const [rows, setRows] = useState<ProcessInput[]>(initialProcesses);
  const [result, setResult] = useState<ReturnType<typeof schedule> | null>(() => schedule(initialProcesses));
  const [error, setError] = useState("");

  const maxTime = useMemo(() => result ? Math.max(...result.timeline.map((segment) => segment.end), 1) : 1, [result]);

  function updateRow(id: number, field: "arrival" | "burst", value: string) {
    setRows((current) => current.map((row) => row.id === id ? { ...row, [field]: value.replace(/[^0-9]/g, "") } : row));
    setResult(null);
    setError("");
  }

  function addProcess() {
    const nextId = Math.max(0, ...rows.map((row) => row.id)) + 1;
    setRows([...rows, { id: nextId, arrival: "", burst: "" }]);
    setResult(null);
  }

  function calculate() {
    if (!rows.length) return setError("Add at least one process before running the schedule.");
    if (rows.some((row) => row.arrival === "" || row.burst === "" || Number(row.burst) <= 0)) return setError("Every process needs an arrival time and a burst time greater than zero.");
    setError("");
    setResult(schedule(rows));
  }

  function reset() {
    setRows([]);
    setResult(null);
    setError("");
  }

  return (
    <main className="app-shell">
      <aside className="brand-rail">
        <div className="brand-mark" role="img" aria-label="SJF Scheduler mark"><i /><i /><i /></div>
        <div className="rail-label">SJF / 01</div>
        <div className="rail-rule" />
        <p className="rail-caption">A browser-native workbench for making preemption visible.</p>
        <div className="rail-bottom"><span className="status-dot" /> Local engine · no server</div>
      </aside>

      <section className="workspace">
        <header className="topbar">
          <div><span className="eyebrow">PROCESS SCHEDULING / WEB EDITION</span><h1>Shortest remaining time,<br /><em>made visible.</em></h1></div>
          <div className="topbar-note"><CircleHelp size={16} /> <span>Preemptive SJF<br />also known as SRTF</span></div>
        </header>

        <section className="intro-strip">
          <div className="intro-index">01</div>
          <p>Build a small queue, run the schedule, and inspect exactly when the CPU changes its mind. This version is self-contained in your browser.</p>
          <ArrowRight className="intro-arrow" size={20} />
        </section>

        <div className="desk-grid">
          <section className="panel input-panel">
            <div className="panel-heading"><div><span className="section-kicker">INPUT SHEET</span><h2>Process queue</h2></div><span className="count-badge">{rows.length.toString().padStart(2, "0")} rows</span></div>
            <p className="panel-copy">Arrival tells us when a process enters the ready queue. Burst tells us how much CPU time it needs.</p>
            <div className="table-head"><span>ID</span><span>ARRIVAL TIME</span><span>BURST TIME</span><span /></div>
            <div className="process-list">
              {rows.length === 0 && <div className="empty-row">The sheet is clear. Add your first process below.</div>}
              {rows.map((row) => <div className="process-row" key={row.id}><span className="process-id">P{row.id}</span><input aria-label={`P${row.id} arrival time`} inputMode="numeric" value={row.arrival} onChange={(event) => updateRow(row.id, "arrival", event.target.value)} placeholder="0" /><input aria-label={`P${row.id} burst time`} inputMode="numeric" value={row.burst} onChange={(event) => updateRow(row.id, "burst", event.target.value)} placeholder="4" /><button className="icon-button" aria-label={`Remove P${row.id}`} onClick={() => { setRows(rows.filter((item) => item.id !== row.id)); setResult(null); }}><Trash2 size={15} /></button></div>)}
            </div>
            <div className="panel-actions"><button className="text-button" onClick={addProcess}><Plus size={16} /> Add process</button><button className="text-button muted" onClick={reset}><RotateCcw size={15} /> Clear sheet</button></div>
            {error && <p className="error-message" role="alert">{error}</p>}
            <button className="run-button" onClick={calculate}><Play size={17} fill="currentColor" /> Run the schedule <span>↗</span></button>
          </section>

          <section className="panel theory-panel">
            <div className="section-kicker">THE RULE</div><h2>Always run<br /><em>the shortest.</em></h2>
            <div className="rule-diagram"><div className="rule-line"><span>READY QUEUE</span><b>→</b><span className="rule-highlight">MIN REMAINING</span></div><div className="rule-line"><span>NEW ARRIVAL</span><b>↘</b><span>PREEMPT IF SHORTER</span></div></div>
            <p className="panel-copy">At every unit of time, the browser checks the ready queue and selects the process with the least remaining burst. Ties resolve by arrival time, then process ID.</p>
            <div className="theory-footer"><span className="status-dot teal" /> deterministic · client-side calculation</div>
          </section>
        </div>

        <section className="timeline-section">
          <div className="section-line"><div><span className="section-kicker">EXECUTION TRACE</span><h2>CPU timeline</h2></div><span className="timeline-legend"><i className="legend-active" /> running <i className="legend-idle" /> idle</span></div>
          <div className="timeline-wrap">
            {result ? <div className="timeline" style={{ gridTemplateColumns: `repeat(${maxTime}, minmax(28px, 1fr))` }}>{result.timeline.map((segment, index) => <div key={`${segment.id}-${segment.start}`} className={`timeline-segment ${segment.id === 0 ? "idle" : index % 3 === 0 ? "warm" : "teal-segment"}`} style={{ gridColumn: `${segment.start + 1} / span ${segment.end - segment.start}` }}><strong>{segment.id === 0 ? "idle" : `P${segment.id}`}</strong><small>{segment.start}—{segment.end}</small></div>)}</div> : <div className="timeline-placeholder"><Activity size={18} /> Run the schedule to reveal the execution trace.</div>}
            {result && <div className="time-axis" style={{ ["--axis-columns" as string]: maxTime + 1 } as CSSProperties}>{Array.from({ length: maxTime + 1 }, (_, index) => <span key={index}>{index}</span>)}</div>}
          </div>
        </section>

        <section className="results-section"><div className="section-line"><div><span className="section-kicker">NUMERICAL PROOF</span><h2>Results ledger</h2></div><span className="formula-note">TAT = CT − AT &nbsp; / &nbsp; WT = TAT − BT</span></div>
          <div className="metric-grid"><div className="metric-card"><Clock3 size={18} /><span>Average waiting</span><strong>{result ? result.avgWaiting.toFixed(2) : "—"}</strong><small>time units</small></div><div className="metric-card accent"><Sigma size={18} /><span>Average turnaround</span><strong>{result ? result.avgTurnaround.toFixed(2) : "—"}</strong><small>time units</small></div><div className="metric-card"><Activity size={18} /><span>Processes completed</span><strong>{result ? result.processes.length : "—"}</strong><small>in this run</small></div></div>
          <div className="results-table"><div className="results-head"><span>PROCESS</span><span>ARRIVAL</span><span>BURST</span><span>COMPLETION</span><span>TURNAROUND</span><span>WAITING</span></div>{result ? result.processes.sort((a, b) => a.id - b.id).map((process) => <div className="results-row" key={process.id}><strong>P{process.id}</strong><span>{process.arrival}</span><span>{process.burst}</span><span>{process.completion}</span><span>{process.turnaround}</span><span className={process.waiting === 0 ? "zero" : ""}>{process.waiting}</span></div>) : <div className="empty-row">Your computed process metrics will appear here.</div>}</div>
        </section>
        <footer className="footer"><span>PREEMPTIVE SJF / WEB EDITION</span><span>Independent browser implementation · no C# dependency</span></footer>
      </section>
    </main>
  );
}
