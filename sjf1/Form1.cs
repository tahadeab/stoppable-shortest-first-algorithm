using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProcessScheduler.Scheduling;

namespace ProcessScheduler
{
    public partial class Form1 : Form
    {
        private readonly List<SchedulingProcess> processes = new List<SchedulingProcess>();
        private bool isScheduling;

        public Form1()
        {
            InitializeComponent();
            Text = "Preemptive SJF Process Scheduler";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AcceptButton = btnAddProcess;
            txtAvgWaitingTime.ReadOnly = true;
            txtAvgTurnaroundTime.ReadOnly = true;
            lblTimeline.AutoEllipsis = true;
        }

        private void btnAddProcess_Click_1(object sender, EventArgs e)
        {
            int arrivalTime;
            int burstTime;
            if (!int.TryParse(txtArrivalTime.Text.Trim(), out arrivalTime) || arrivalTime < 0)
            {
                ShowValidation("Arrival time must be a non-negative integer.");
                txtArrivalTime.Focus();
                return;
            }
            if (!int.TryParse(txtBurstTime.Text.Trim(), out burstTime) || burstTime <= 0)
            {
                ShowValidation("Burst time must be a positive integer.");
                txtBurstTime.Focus();
                return;
            }
            if (isScheduling) return;

            var process = new SchedulingProcess(processes.Count + 1, arrivalTime, burstTime);
            processes.Add(process);
            lstProcesses.Items.Add(FormatProcess(process));
            txtArrivalTime.Clear();
            txtBurstTime.Clear();
            txtArrivalTime.Focus();
            ClearResults();
        }

        private async void btnStartScheduling_Click_1(object sender, EventArgs e)
        {
            if (processes.Count == 0)
            {
                MessageBox.Show("Add at least one process before starting the simulation.", "No processes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (isScheduling) return;

            isScheduling = true;
            btnStartScheduling.Enabled = false;
            btnAddProcess.Enabled = false;
            ClearResults();
            try
            {
                var snapshot = processes.Select(p => new SchedulingProcess(p.Id, p.ArrivalTime, p.BurstTime)).ToList();
                var result = await Task.Run(() => SjfPreemptiveScheduler.Schedule(snapshot));
                lstResults.BeginUpdate();
                foreach (var process in result.Processes.OrderBy(p => p.Id))
                {
                    lstResults.Items.Add(string.Format("P{0}: CT={1}, TAT={2}, WT={3}", process.Id, process.CompletionTime, process.TurnaroundTime, process.WaitingTime));
                }
                lstResults.EndUpdate();
                txtAvgWaitingTime.Text = result.AverageWaitingTime.ToString("F2");
                txtAvgTurnaroundTime.Text = result.AverageTurnaroundTime.ToString("F2");
                lblTimeline.Text = string.Join("  |  ", result.Timeline.Select(FormatSegment));
            }
            catch (Exception ex)
            {
                MessageBox.Show("The schedule could not be calculated: " + ex.Message, "Scheduling error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isScheduling = false;
                btnStartScheduling.Enabled = true;
                btnAddProcess.Enabled = true;
            }
        }

        private static string FormatProcess(SchedulingProcess process)
        {
            return string.Format("P{0}  |  Arrival: {1}  |  Burst: {2}", process.Id, process.ArrivalTime, process.BurstTime);
        }

        private static string FormatSegment(ExecutionSegment segment)
        {
            return string.Format("{0}[{1}-{2}]", segment.IsIdle ? "Idle" : "P" + segment.ProcessId, segment.StartTime, segment.EndTime);
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ClearResults()
        {
            lstResults.Items.Clear();
            txtAvgWaitingTime.Clear();
            txtAvgTurnaroundTime.Clear();
            lblTimeline.Text = "Add processes, then start the simulation.";
        }

        private void lstProcesses_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstResults_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtArrivalTime_TextChanged(object sender, EventArgs e) { }
        private void txtBurstTime_TextChanged(object sender, EventArgs e) { }
        private void txtAvgWaitingTime_TextChanged(object sender, EventArgs e) { }
        private void txtAvgTurnaroundTime_TextChanged(object sender, EventArgs e) { }
        private void lblTimeline_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void txtBurstTime_TextChanged_1(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
