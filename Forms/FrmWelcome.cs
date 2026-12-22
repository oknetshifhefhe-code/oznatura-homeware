// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OzNaturaHomeware.Forms
{
    public partial class FrmWelcome : Form
    {
        private MainDashboard _parentFrame; 
        private PictureBox pbHeroBanner;
        private Label lblWelcomeMessage;
        private GroupBox gbAboutUs;
        private RichTextBox rtbMissionStatement;
        private MenuStrip msMainMenu;
        private Button btnExploreCatalogue; // Transition button instance control variable

        // Updated constructor to accept master dashboard container references
        public FrmWelcome(MainDashboard parentShell)
        {
            this._parentFrame = parentShell;
            InitializeComponentLayout();
        }

        // Keep default fallback constructor for individual views compatibility
        public FrmWelcome()
        {
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.Name = "FrmWelcome";
            this.Text = "Welcome to OzNatura Homeware";
            this.Size = new Size(880, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 248);

            msMainMenu = new MenuStrip();

            ToolStripMenuItem menuAbout = new ToolStripMenuItem("About");
            menuAbout.Click += new EventHandler(MenuAbout_Click);

            ToolStripMenuItem menuShop = new ToolStripMenuItem("Go to Shop");
            menuShop.Click += new EventHandler(MenuShop_Click);

            msMainMenu.Items.Add(menuAbout);
            msMainMenu.Items.Add(menuShop);
            this.MainMenuStrip = msMainMenu;
            this.Controls.Add(msMainMenu);

            lblWelcomeMessage = new Label
            {
                Text = "Welcome to OzNatura Homeware Hub!",
                Location = new Point(30, 40),
                Size = new Size(800, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblWelcomeMessage);

            pbHeroBanner = new PictureBox
            {
                Location = new Point(30, 80),
                Size = new Size(800, 160), // Reduced height slightly to leave breathing room for the navigation button below
                SizeMode = PictureBoxSizeMode.CenterImage,
                BorderStyle = BorderStyle.FixedSingle
            };

            string bannerPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "welcome_banner.jpg");
            if (File.Exists(bannerPath)) pbHeroBanner.Image = Image.FromFile(bannerPath);
            this.Controls.Add(pbHeroBanner);

            gbAboutUs = new GroupBox
            {
                Text = "🌿 About OzNatura Homeware",
                Location = new Point(30, 260), // Moved up to balance window area proportions cleanly
                Size = new Size(800, 260),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73)
            };

            rtbMissionStatement = new RichTextBox
            {
                Location = new Point(20, 30),
                Size = new Size(760, 210),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.Black
            };

            rtbMissionStatement.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbMissionStatement.AppendText("Our Mission & Organizational Core Values\n");
            rtbMissionStatement.AppendText("To provide premium, durable pre-owned alternatives that protect both your household budget and the environment.\n\n");

            rtbMissionStatement.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbMissionStatement.AppendText("Our Unwavering Commitment to Sustainability\n");
            rtbMissionStatement.AppendText("Every single kitchenware, décor piece, and storage solution kept in active circulation directly reduces local municipal landfill pressure and cuts global packaging waste.\n\n");

            rtbMissionStatement.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbMissionStatement.AppendText("The Tangible Benefits of Selecting Reusable Homeware\n");
            rtbMissionStatement.AppendText("• Significant financial savings compared to traditional retail pricing.\n• Access to unique, durable vintage materials.\n• Direct personal participation in global green carbon reduction efforts.");

            gbAboutUs.Controls.Add(rtbMissionStatement);
            this.Controls.Add(gbAboutUs);

            // STEP 3 NAVIGATION BUTTON HOOK: Large actionable transition element
            btnExploreCatalogue = new Button
            {
                Text = "🛍️ Explore Sustainable Catalogue Now 👉",
                Location = new Point(30, 540),
                Size = new Size(800, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 165, 120), // Matches theme brand color accents
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExploreCatalogue.Click += new EventHandler(MenuShop_Click); // Route interaction logic handler safely
            this.Controls.Add(btnExploreCatalogue);
        }

        private void MenuAbout_Click(object sender, EventArgs e)
        {
            FrmAbout aboutForm = new FrmAbout();
            aboutForm.ShowDialog();
        }

        // FIXED USER INTERACTION INTERFACE: Changes subform window smoothly within parent container
        private void MenuShop_Click(object sender, EventArgs e)
        {
            if (_parentFrame != null)
            {
                _parentFrame.LoadSubForm(new FrmShop(_parentFrame));
            }
            else
            {
                // Fallback action if form is opened detached from main engine console
                FrmShop shopForm = new FrmShop();
                this.Hide();
                shopForm.ShowDialog();
                this.Close();
            }
        }
    }
}