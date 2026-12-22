// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OzNaturaHomeware.Forms
{
    // About Form created and named cleanly
    public partial class FrmAbout : Form
    {
        private Label lblAppName;
        private Label lblDeveloperInfo;
        private Label lblCredits;
        private Button btnOK; // OK button added to close form

        public FrmAbout()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            // Set Modal Form Properties
            this.Name = "FrmAbout";
            this.Text = "About OzNatura Homeware Hub";
            this.Size = new Size(420, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 248);

            // Application Branding Title
            lblAppName = new Label
            {
                Text = "🌿 OzNatura Homeware Retail System",
                Location = new Point(20, 25),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Display App/System Information
            lblDeveloperInfo = new Label
            {
                Text = "Version 1.0.0 (2026)\n" +
                       "Developed for ICT2611 Portfolio Assessment\n\n" +
                       "Student Name: O.K. Netshifhefhe\n" +
                       "Student Number: 12433225",
                Location = new Point(30, 75),
                Size = new Size(340, 90),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopCenter
            };

            lblCredits = new Label
            {
                Text = "Promoting environmental sustainability through local circular economies and green homeware reuse initiatives.",
                Location = new Point(30, 175),
                Size = new Size(340, 45),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.DarkSlateGray,
                TextAlign = ContentAlignment.TopCenter
            };

            // OK button - code added to close the About Form
            btnOK = new Button
            {
                Text = "OK",
                Location = new Point(150, 230),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 43, 73),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOK.Click += new EventHandler(BtnOK_Click);

            // Append everything safely to the form container view
            this.Controls.AddRange(new Control[] { lblAppName, lblDeveloperInfo, lblCredits, btnOK });
        }

        // Action event configuration to exit the modal window cleanly
        private void BtnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}