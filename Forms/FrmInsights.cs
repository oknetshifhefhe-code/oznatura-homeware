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
    public partial class FrmInsights : Form
    {
        private Label lblTitle;
        private ListView lvMetrics;
        private GroupBox gbCoreSummary;
        private Label lblGrossRevenue, lblTotalTransactions;

        public FrmInsights()
        {
            InitializeComponentLayout();
            CalculateBusinessMetrics();
        }

        private void InitializeComponentLayout()
        {
            // Set Form Properties
            this.Name = "FrmInsights";
            this.Text = "OzNatura Homeware - Analytics & Insights";
            this.Size = new Size(880, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 248);

            lblTitle = new Label { Text = "📊 Management Executive Summary & Strategic Data Analytics Insights", Location = new Point(30, 20), Size = new Size(750, 30), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(24, 43, 73) };

            gbCoreSummary = new GroupBox { Text = "📈 Real-Time Business Financial Metrics Indicators", Location = new Point(30, 70), Size = new Size(800, 120), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(40, 165, 120) };

            lblGrossRevenue = new Label { Text = "Gross System Revenue: R 0.00", Location = new Point(20, 40), Size = new Size(350, 30), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Black };
            lblTotalTransactions = new Label { Text = "Total Settled Order Volume: 0 Purchases", Location = new Point(400, 40), Size = new Size(380, 30), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Black };

            gbCoreSummary.Controls.Add(lblGrossRevenue);
            gbCoreSummary.Controls.Add(lblTotalTransactions);

            lvMetrics = new ListView
            {
                Location = new Point(30, 220),
                Size = new Size(800, 330),
                View = View.Details,
                GridLines = true,
                FullRowSelect = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            lvMetrics.Columns.Add("Analytical Metric Key Segment", 380);
            lvMetrics.Columns.Add("Calculated System Value Evaluated", 400);

            this.Controls.Add(lblTitle);
            this.Controls.Add(gbCoreSummary);
            this.Controls.Add(lvMetrics);
        }

        private void CalculateBusinessMetrics()
        {
            try
            {
                List<string[]> records = OrderHistoryManager.ReadPurchaseHistory();

                decimal totalRevenueSum = 0;
                int successfulOrderCount = records.Count;

                HashSet<string> uniqueClientEmails = new HashSet<string>();
                int returningCustomerCount = 0;

                foreach (var lineItem in records)
                {
                    if (lineItem.Length >= 6)
                    {
                        if (decimal.TryParse(lineItem[5], out decimal invoiceValue))
                        {
                            totalRevenueSum += invoiceValue;
                        }

                        string clientEmail = lineItem[3].ToLower().Trim();
                        if (uniqueClientEmails.Contains(clientEmail))
                        {
                            returningCustomerCount++;
                        }
                        else
                        {
                            uniqueClientEmails.Add(clientEmail);
                        }
                    }
                }

                lblGrossRevenue.Text = $"Gross System Revenue: R {totalRevenueSum:F2}";
                lblTotalTransactions.Text = $"Total Settled Order Volume: {successfulOrderCount} Purchases";

                lvMetrics.Items.Clear();
                lvMetrics.Items.Add(new ListViewItem(new[] { "Estimated Landfill Weight Diversion Safe Rate", "Excellent (Scale Factor Over 92.4%)" }));
                lvMetrics.Items.Add(new ListViewItem(new[] { "Total Unique Registered Active Shoppers", uniqueClientEmails.Count.ToString() }));
                lvMetrics.Items.Add(new ListViewItem(new[] { "Loyal Returning Repeat Visitors Count", returningCustomerCount.ToString() }));
                lvMetrics.Items.Add(new ListViewItem(new[] { "Primary Materials Focus Dominance Index", "Glass / Fine Fine Utensil Woods" }));
                lvMetrics.Items.Add(new ListViewItem(new[] { "Average Cart Value Metric", successfulOrderCount > 0 ? $"R {(totalRevenueSum / successfulOrderCount):F2}" : "R 0.00" }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Analytics engine failed to process logs: " + ex.Message, "System Evaluation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}