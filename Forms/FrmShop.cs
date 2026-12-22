// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OzNaturaHomeware.Models;

namespace OzNaturaHomeware.Forms
{
    public partial class FrmShop : Form
    {
        private MainDashboard _parentFrame;

        // Visual Layout Components
        private Label lblTitle, lblCheckGroup, lblTotalDisplay, lblDate, lblImagePreview;
        private GroupBox gbCategories;
        private RadioButton rbKitchenware, rbDecor, rbStorage;
        private CheckedListBox clbProducts;
        private TextBox txtTotalBalance;
        private DateTimePicker dtpTransactionDate;
        private PictureBox pbProductPreview;
        private Button btnNextToCheckout;

        // Tracking lists for population state
        private Dictionary<string, double> _currentCategoryItems = new Dictionary<string, double>();

        public FrmShop(MainDashboard parentShell)
        {
            this._parentFrame = parentShell;
            InitializeComponentLayout();
            SetupDefaultWelcomeState();
        }

        public FrmShop()
        {
            InitializeComponentLayout();
            SetupDefaultWelcomeState();
        }

        private void InitializeComponentLayout()
        {
            this.Name = "FrmShop";
            this.Text = "OzNatura Homeware - Sustainable Catalogue Selector";
            this.Size = new Size(880, 600);
            this.BackColor = Color.FromArgb(245, 247, 248);

            lblTitle = new Label { Text = "🌿 Dynamic Eco-Line Product Selection Panel", Location = new Point(30, 15), Size = new Size(600, 30), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(24, 43, 73) };

            // RadioButtons Group Setup
            gbCategories = new GroupBox { Text = "Select Homeware Department", Location = new Point(30, 60), Size = new Size(340, 130), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            rbKitchenware = new RadioButton { Text = "Bamboo Kitchenware Collection", Location = new Point(20, 30), Size = new Size(280, 24), Font = new Font("Segoe UI", 10, FontStyle.Regular) };
            rbDecor = new RadioButton { Text = "Upcycled Glass Décor Sets", Location = new Point(20, 60), Size = new Size(280, 24), Font = new Font("Segoe UI", 10, FontStyle.Regular) };
            rbStorage = new RadioButton { Text = "Organic Hemp Storage Bins", Location = new Point(20, 90), Size = new Size(280, 24), Font = new Font("Segoe UI", 10, FontStyle.Regular) };

            rbKitchenware.CheckedChanged += new EventHandler(RadioButton_CheckedChanged);
            rbDecor.CheckedChanged += new EventHandler(RadioButton_CheckedChanged);
            rbStorage.CheckedChanged += new EventHandler(RadioButton_CheckedChanged);

            gbCategories.Controls.AddRange(new Control[] { rbKitchenware, rbDecor, rbStorage });

            // CheckedLists Setup
            lblCheckGroup = new Label { Text = "Select Sustainable Retail Line Items:", Location = new Point(30, 210), Size = new Size(340, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            clbProducts = new CheckedListBox
            {
                Location = new Point(30, 235),
                Size = new Size(340, 220),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                CheckOnClick = true
            };

            clbProducts.ItemCheck += new ItemCheckEventHandler(CheckedListBox1_ItemCheck);
            clbProducts.SelectedIndexChanged += new EventHandler(ClbProducts_SelectedIndexChanged);

            // Total Text Field Layout
            lblTotalDisplay = new Label { Text = "Aggregated Basket Summary Balance Due:", Location = new Point(410, 55), Size = new Size(400, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtTotalBalance = new TextBox { Location = new Point(410, 80), Size = new Size(400, 30), Font = new Font("Segoe UI", 12, FontStyle.Bold), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Text = "R 0.00", TextAlign = HorizontalAlignment.Right };

            // Interactive Dropdown Calendar Control
            lblDate = new Label { Text = "🗓 Schedule / Select Transaction Date:", Location = new Point(410, 130), Size = new Size(400, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dtpTransactionDate = new DateTimePicker
            {
                Location = new Point(410, 155),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm:ss",
                Value = DateTime.Now
            };

            // Dynamic Image Preview Panel Configurations
            lblImagePreview = new Label { Text = "📸 Selected Product Image Preview:", Location = new Point(410, 200), Size = new Size(400, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            pbProductPreview = new PictureBox
            {
                Location = new Point(410, 225),
                Size = new Size(400, 150),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            // Button to Navigate to Checkout Interface
            btnNextToCheckout = new Button
            {
                Text = "🔒 Forward Secure Data to Checkout Interface 👉",
                Location = new Point(410, 410),
                Size = new Size(400, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 165, 120),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNextToCheckout.Click += new EventHandler(BtnNextToCheckout_Click);

            // Assemble UI Elements
            this.Controls.Add(lblTitle);
            this.Controls.Add(gbCategories);
            this.Controls.Add(lblCheckGroup);
            this.Controls.Add(clbProducts);
            this.Controls.Add(lblTotalDisplay);
            this.Controls.Add(txtTotalBalance);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtpTransactionDate);
            this.Controls.Add(lblImagePreview);
            this.Controls.Add(pbProductPreview);
            this.Controls.Add(btnNextToCheckout);
        }

        private void SetupDefaultWelcomeState()
        {
            rbKitchenware.Checked = true;
        }

        private double ExtractPriceFromString(string textLine)
        {
            if (string.IsNullOrEmpty(textLine)) return 0.0;

            Match amountMatch = Regex.Match(textLine, @"R?\s?(\d+[\.,]\d{2})");
            if (amountMatch.Success)
            {
                if (double.TryParse(amountMatch.Groups[1].Value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double valueResult))
                {
                    return valueResult;
                }
            }
            return 0.0;
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton selectedRadio = sender as RadioButton;
            if (selectedRadio == null || !selectedRadio.Checked) return;

            clbProducts.Items.Clear();
            _currentCategoryItems.Clear();
            ClearImagePreview();

            if (selectedRadio == rbKitchenware)
            {
                _currentCategoryItems.Add("Organic Bamboo Salad Bowl (R 249.50)", 249.50);
                _currentCategoryItems.Add("Reusable Bamboo Drinking Straw Pack (R 85.00)", 85.00);
                _currentCategoryItems.Add("Recycled Fiber Plates Set (R 310.00)", 310.00);
            }
            else if (selectedRadio == rbDecor)
            {
                _currentCategoryItems.Add("Upcycled Tinted Glass Floral Vase (R 420.00)", 420.00);
                _currentCategoryItems.Add("Handcrafted Driftwood Desktop Frame (R 195.00)", 195.00);
                _currentCategoryItems.Add("Eco-Wax Natural Soy Candle Pot (R 135.00)", 135.00);
            }
            else if (selectedRadio == rbStorage)
            {
                _currentCategoryItems.Add("Woven Organic Hemp Utility Bin (R 280.00)", 280.00);
                _currentCategoryItems.Add("Recycled Canvas Closet Hanging Organizer (R 340.00)", 340.00);
                _currentCategoryItems.Add("Eco-Friendly Braided Seagrass Chest (R 550.00)", 550.00);
            }

            foreach (var stockEntry in _currentCategoryItems.Keys)
            {
                clbProducts.Items.Add(stockEntry);
            }

            if (clbProducts.Items.Count > 0)
            {
                clbProducts.SelectedIndex = 0;
            }

            RecalculateSelectionBasketTotal();
        }

        private void CheckedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(RecalculateSelectionBasketTotal));
        }

        private void ClbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (clbProducts.SelectedItem == null) return;
            UpdatePreviewDisplay(clbProducts.SelectedItem.ToString());
        }

        private void UpdatePreviewDisplay(string fullItemString)
        {
            string selectedItemName = fullItemString.Split('(')[0].Trim();

            // Base filenames to locate
            string baseFileName = "category_kitchen";
            if (rbDecor.Checked) baseFileName = "category_decor";
            else if (rbStorage.Checked) baseFileName = "category_storage";

            string resolvedImagePath = null;
            string executionDir = AppDomain.CurrentDomain.BaseDirectory;

            // Arrays of potential directory layers and extensions to prevent path missing errors
            string[] searchPaths = new string[]
            {
                Path.Combine(executionDir, "Assets"),
                Path.Combine(executionDir, "..", "..", "Assets"),
                Path.Combine(executionDir, "..", "..", "..", "Assets"),
                Path.Combine(executionDir, "..", "..", "..", "..", "Assets")
            };

            string[] extensions = new string[] { ".png", ".jpg", ".jpeg", ".bmp" };

            // Scan systematically for the files
            foreach (string folderPath in searchPaths)
            {
                foreach (string ext in extensions)
                {
                    string testPath = Path.Combine(folderPath, baseFileName + ext);
                    if (File.Exists(testPath))
                    {
                        resolvedImagePath = testPath;
                        break;
                    }
                }
                if (resolvedImagePath != null) break;
            }

            Bitmap canvasContainer = new Bitmap(400, 150);
            using (Graphics g = Graphics.FromImage(canvasContainer))
            {
                g.Clear(Color.White);

                if (resolvedImagePath != null)
                {
                    try
                    {
                        using (Image productImg = Image.FromFile(resolvedImagePath))
                        {
                            g.DrawImage(productImg, new Rectangle(10, 5, 380, 100));
                        }
                    }
                    catch
                    {
                        RenderEcoPlaceholder(g);
                    }
                }
                else
                {
                    RenderEcoPlaceholder(g);
                }

                using (Pen dividerPen = new Pen(Color.FromArgb(210, 215, 220), 1))
                {
                    g.DrawLine(dividerPen, 10, 115, 390, 115);
                }

                using (Font labelFont = new Font("Segoe UI", 9, FontStyle.Bold))
                {
                    string labelText = selectedItemName.ToUpper();
                    SizeF textDimensions = g.MeasureString(labelText, labelFont);
                    float centerXPivot = (400 - textDimensions.Width) / 2;

                    using (Brush textBrush = new SolidBrush(Color.FromArgb(24, 43, 73)))
                    {
                        g.DrawString(labelText, labelFont, textBrush, centerXPivot, 125);
                    }
                }
            }

            if (pbProductPreview.Image != null) pbProductPreview.Image.Dispose();
            pbProductPreview.Image = canvasContainer;
        }

        private void RenderEcoPlaceholder(Graphics g)
        {
            using (Brush decorativeBrush = new SolidBrush(Color.FromArgb(235, 240, 245)))
            {
                g.FillRectangle(decorativeBrush, new Rectangle(10, 5, 380, 100));
            }
            using (Font ecoIconFont = new Font("Segoe UI", 24))
            {
                g.DrawString("🌿", ecoIconFont, Brushes.SeaGreen, new PointF(180, 35));
            }
        }

        private void ClearImagePreview()
        {
            if (pbProductPreview.Image != null)
            {
                pbProductPreview.Image.Dispose();
                pbProductPreview.Image = null;
            }
        }

        private void RecalculateSelectionBasketTotal()
        {
            double accumulatedSum = 0.0;

            if (_parentFrame != null) _parentFrame.ShoppingCart.Clear();

            string currentCategory = "General Homeware";
            string currentMaterial = "Sustainable Blend";

            if (rbKitchenware.Checked) { currentCategory = "Kitchenware"; currentMaterial = "Bamboo"; }
            else if (rbDecor.Checked) { currentCategory = "Decor"; currentMaterial = "Upcycled Glass"; }
            else if (rbStorage.Checked) { currentCategory = "Storage"; currentMaterial = "Organic Hemp"; }

            foreach (string lineItemString in clbProducts.CheckedItems)
            {
                double derivedPrice = ExtractPriceFromString(lineItemString);
                accumulatedSum += derivedPrice;

                if (_parentFrame != null)
                {
                    string cleanProductName = lineItemString.Split('(')[0].Trim();

                    Product structuredProduct = new Product(
                        cleanProductName,
                        currentCategory,
                        currentMaterial,
                        (decimal)derivedPrice,
                        "Pre-owned Excellent"
                    );

                    _parentFrame.ShoppingCart.Add(structuredProduct);
                }
            }

            txtTotalBalance.Text = "R " + accumulatedSum.ToString("F2");
        }

        private void BtnNextToCheckout_Click(object sender, EventArgs e)
        {
            if (_parentFrame != null)
            {
                _parentFrame.LoadSubForm(new FrmCheckout(_parentFrame));
            }
        }
    }
}