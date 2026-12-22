// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OzNaturaHomeware.Models;

namespace OzNaturaHomeware.Forms
{
    public partial class MainDashboard : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Product> ShoppingCart { get; set; } = new List<Product>();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Product> GlobalShoppingBasket
        {
            get => ShoppingCart;
            set => ShoppingCart = value;
        }

        private Panel pnlSidebar;
        private Panel pnlMainContent;
        private Panel pnlFooter;
        private Label lblFooterCredentials;
        private PictureBox pbLogo;

        private Button btnWelcome;
        private Button btnCatalogue;
        private Button btnCheckout;
        private Button btnHistory;
        private Button btnInsights;

        public MainDashboard()
        {
            InitializeComponent();
            InitializeMasterLayout();
        }

        private void InitializeMasterLayout()
        {
            this.Text = "OzNatura Homeware - Sustainable Shop Admin Console";
            this.Size = new Size(1100, 700);
            this.ClientSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            pnlSidebar = new Panel
            {
                Size = new Size(220, this.ClientSize.Height - 40),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(24, 43, 73),
                Dock = DockStyle.Left
            };

            pbLogo = new PictureBox
            {
                Location = new Point(10, 15),
                Size = new Size(200, 90),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo_navy_aurora.png");
            if (File.Exists(assetsPath))
            {
                pbLogo.Image = Image.FromFile(assetsPath);
            }
            pnlSidebar.Controls.Add(pbLogo);

            pnlMainContent = new Panel
            {
                Size = new Size(this.ClientSize.Width - 220, this.ClientSize.Height - 40),
                Location = new Point(220, 0),
                BackColor = Color.WhiteSmoke,
                Dock = DockStyle.Fill
            };

            pnlFooter = new Panel
            {
                Size = new Size(this.ClientSize.Width, 40),
                BackColor = Color.FromArgb(18, 30, 49),
                Dock = DockStyle.Bottom
            };

            lblFooterCredentials = new Label
            {
                Text = "Developer: Oznacia Khuthadzo Netshifhefhe (Student Number: 12433225) | ICT2611 GUI C# PROJECT D",
                Location = new Point(15, 12),
                Size = new Size(850, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.White
            };
            pnlFooter.Controls.Add(lblFooterCredentials);

            btnWelcome = CreateNavButton("Welcome Screen", 130);
            btnCatalogue = CreateNavButton("Browse Catalogue", 190);
            btnCheckout = CreateNavButton("Customer Checkout", 250);
            btnHistory = CreateNavButton("Order History", 310);
            btnInsights = CreateNavButton("Business Insights", 370);

            // Linked tracking definitions for all operational views
            btnWelcome.Click += (s, e) => LoadSubForm(new FrmWelcome(this)); // FIXED: Passed 'this' context reference
            btnCatalogue.Click += (s, e) => LoadSubForm(new FrmShop(this));
            btnCheckout.Click += (s, e) => LoadSubForm(new FrmCheckout(this));
            btnHistory.Click += (s, e) => LoadSubForm(new FrmHistory(this));
            btnInsights.Click += (s, e) => LoadSubForm(new FrmInsights());

            pnlSidebar.Controls.AddRange(new Control[] { btnWelcome, btnCatalogue, btnCheckout, btnHistory, btnInsights });

            this.Controls.Add(pnlMainContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlFooter);

            // Automatically passes parent panel context engine to default landing screen on execution setup
            LoadSubForm(new FrmWelcome(this));
        }

        private Button CreateNavButton(string text, int topPosition)
        {
            return new Button
            {
                Text = text,
                Location = new Point(10, topPosition),
                Size = new Size(200, 45),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(34, 58, 96),
                Cursor = Cursors.Hand
            };
        }

        public void LoadSubForm(Form subForm)
        {
            if (pnlMainContent.Controls.Count > 0)
            {
                pnlMainContent.Controls[0].Dispose();
            }

            pnlMainContent.Controls.Clear();

            subForm.TopLevel = false;
            subForm.FormBorderStyle = FormBorderStyle.None;
            subForm.Dock = DockStyle.Fill;

            pnlMainContent.Controls.Add(subForm);
            subForm.Show();
        }

        public void NavigateToChildForm(Form childForm)
        {
            LoadSubForm(childForm);
        }
    }
}