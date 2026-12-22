// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OzNaturaHomeware.Models;

namespace OzNaturaHomeware.Forms
{
    public partial class FrmHistory : Form
    {
        private MainDashboard _parentFrame; // Track the main control frame state reference
        private Label lblTitle;
        private DataGridView dgvLogs;
        private Button btnGoToInsights; // Transition action navigation button

        // Updated constructor to safely store dashboard references
        public FrmHistory(MainDashboard parentShell)
        {
            this._parentFrame = parentShell;
            InitializeComponentLayout();
            LoadPurchaseHistoryDataGrid();
        }

        // Keep fallback blank constructor for designer window views parsing
        public FrmHistory()
        {
            InitializeComponentLayout();
            LoadPurchaseHistoryDataGrid();
        }

        private void InitializeComponentLayout()
        {
            // Set Form Properties
            this.Name = "FrmHistory";
            this.Text = "OzNatura Homeware - Transaction History";
            this.Size = new Size(880, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 248);

            lblTitle = new Label
            {
                Text = "📜 Historical Permanent Transaction Audit Ledger (Flat-File Engine)",
                Location = new Point(30, 20),
                Size = new Size(700, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73)
            };

            // Adjusted size slightly down to 420px height to leave clean spacing for the navigation button below
            dgvLogs = new DataGridView
            {
                Location = new Point(30, 70),
                Size = new Size(800, 420),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false
            };

            dgvLogs.Columns.Add("colInv", "Invoice Ref");
            dgvLogs.Columns.Add("colDate", "Transaction Date");
            dgvLogs.Columns.Add("colClient", "Registered Client Name");
            dgvLogs.Columns.Add("colEmail", "Email Contact");
            dgvLogs.Columns.Add("colPref", "Logistics Option");
            dgvLogs.Columns.Add("colTotal", "Settled Total");

            // Add navigation button linking straight to insights screen
            btnGoToInsights = new Button
            {
                Text = "📊 View Business Performance Insights 👉",
                Location = new Point(530, 510),
                Size = new Size(300, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 43, 73),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnGoToInsights.Click += (s, e) =>
            {
                if (_parentFrame != null)
                {
                    _parentFrame.LoadSubForm(new FrmInsights());
                }
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(dgvLogs);
            this.Controls.Add(btnGoToInsights);
        }

        private void LoadPurchaseHistoryDataGrid()
        {
            try
            {
                List<string[]> matrixRows = OrderHistoryManager.ReadPurchaseHistory();
                dgvLogs.Rows.Clear();

                foreach (string[] components in matrixRows)
                {
                    if (components.Length >= 6)
                    {
                        dgvLogs.Rows.Add(components[0], components[1], components[2], components[3], components[4], "R " + components[5]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to pull standard archival data rows: " + ex.Message, "Data Extraction Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}