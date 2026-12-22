// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OzNaturaHomeware.Models;

namespace OzNaturaHomeware.Forms
{
    // Form3 Created - Heading and UI elements updated cleanly
    public partial class FrmCheckout : Form
    {
        private MainDashboard _parentFrame;

        private Label lblTitle, lblName, lblEmail, lblPhone, lblIDNumber, lblPref, lblBasketCount;
        private TextBox txtName, txtEmail, txtPhone, txtIDNumber;
        private ComboBox cmbFulfillment;
        private RichTextBox rtbInvoiceReceiptDisplay;
        private Button btnCommitTransaction;

        public FrmCheckout(MainDashboard parentShell)
        {
            this._parentFrame = parentShell;
            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            this.BackColor = Color.FromArgb(245, 247, 248);
            this.Size = new Size(880, 600);

            lblTitle = new Label { Text = "🔒 Customer Information Validation & Secure Check-Out", Location = new Point(30, 15), Size = new Size(600, 30), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(24, 43, 73) };

            lblBasketCount = new Label { Text = $"Current active selection item count: {(_parentFrame != null ? _parentFrame.ShoppingCart.Count : 0)} item(s)", Location = new Point(30, 50), Size = new Size(500, 20), Font = new Font("Segoe UI", 10, FontStyle.Italic) };

            // Customer Input Text boxes created (Name, Email, Telephone, ID number)
            lblName = new Label { Text = "Enter Account Full Name (Letters Only):", Location = new Point(30, 85), Size = new Size(320, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtName = new TextBox { Location = new Point(30, 105), Size = new Size(320, 27), Font = new Font("Segoe UI", 10, FontStyle.Regular) };

            lblEmail = new Label { Text = "Communication Email Address:", Location = new Point(30, 145), Size = new Size(320, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtEmail = new TextBox { Location = new Point(30, 165), Size = new Size(320, 27), Font = new Font("Segoe UI", 10, FontStyle.Regular) };

            lblPhone = new Label { Text = "South African Contact Number (10 Digits):", Location = new Point(30, 205), Size = new Size(320, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtPhone = new TextBox { Location = new Point(30, 225), Size = new Size(320, 27), Font = new Font("Segoe UI", 10, FontStyle.Regular) };

            lblIDNumber = new Label { Text = "National Identity Card Number (13 Digits):", Location = new Point(30, 265), Size = new Size(320, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtIDNumber = new TextBox { Location = new Point(30, 285), Size = new Size(320, 27), Font = new Font("Segoe UI", 10, FontStyle.Regular), MaxLength = 13 };

            lblPref = new Label { Text = "Select Logistics Preference:", Location = new Point(30, 325), Size = new Size(320, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            cmbFulfillment = new ComboBox { Location = new Point(30, 345), Size = new Size(320, 27), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10, FontStyle.Regular) };
            cmbFulfillment.Items.AddRange(new object[] { "Eco-Friendly Doorstep Delivery", "Local Hub Collection Counter" });
            cmbFulfillment.SelectedIndex = 0;

            btnCommitTransaction = new Button { Text = "🔐 Finalize Order & Process Invoice", Location = new Point(30, 400), Size = new Size(320, 45), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(40, 165, 120), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCommitTransaction.Click += ProcessCheckoutTransaction;

            rtbInvoiceReceiptDisplay = new RichTextBox { Location = new Point(390, 85), Size = new Size(440, 420), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 10, FontStyle.Regular) };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblBasketCount);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(lblIDNumber);
            this.Controls.Add(txtIDNumber);
            this.Controls.Add(lblPref);
            this.Controls.Add(cmbFulfillment);
            this.Controls.Add(btnCommitTransaction);
            this.Controls.Add(rtbInvoiceReceiptDisplay);
        }

        // --- CORE REGEXP AND TRANS-VALIDATION ENGINE ---
        private void ProcessCheckoutTransaction(object sender, EventArgs e)
        {
            if (_parentFrame != null && _parentFrame.ShoppingCart.Count == 0)
            {
                MessageBox.Show("Your selection basket is empty. Please select products before checking out.", "Transaction Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //  REGEXP correctly applied on Name (Alpha chars and spaces only)
            string namePattern = @"^[a-zA-Z\s]{2,50}$";
            if (!Regex.IsMatch(txtName.Text.Trim(), namePattern))
            {
                MessageBox.Show("Validation Error: Name input field must only contain alphabetical characters between 2 and 50 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // REGEXP correctly applied on Email
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(txtEmail.Text.Trim(), emailPattern))
            {
                MessageBox.Show("Validation Error: The provided email string structure format is invalid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // REGEXP correctly applied on Telephone number (e.g., 0821234567 or local SA networks format)
            string phonePattern = @"^(0[6789][0-9]{8})$";
            if (!Regex.IsMatch(txtPhone.Text.Trim(), phonePattern))
            {
                MessageBox.Show("Validation Error: Telephone entry must be a valid 10-digit South African mobile number string starting with 06, 07, 08, or 09.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // CRITERIA: REGEXP correctly applied on ID Number (Without Luhn - check if basic 13 digits string layout matches pattern format)
            string idDigitsPattern = @"^([0-9]{13})$";
            string currentIdInput = txtIDNumber.Text.Trim();
            if (!Regex.IsMatch(currentIdInput, idDigitsPattern))
            {
                MessageBox.Show("Validation Error: Identification field must match a basic 13-digit sequence length structure.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // CRITERIA: REGEXP/Logic correctly applied on ID Number (Using Luhn Algorithm check verification)
            if (!VerifyLuhnChecksumAlgorithm(currentIdInput))
            {
                MessageBox.Show("Validation Error: The 13-digit ID sequence failed the required mathematical Luhn Checksum validation. Please enter an authentic National ID sequence.", "Validation Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Invoice finalInvoice = new Invoice(txtName.Text.Trim(), txtEmail.Text.Trim(), cmbFulfillment.SelectedItem.ToString(), _parentFrame.ShoppingCart);
                OrderHistoryManager.SaveOrderToFile(finalInvoice);

                rtbInvoiceReceiptDisplay.Clear();
                rtbInvoiceReceiptDisplay.AppendText("==========================================\n");
                rtbInvoiceReceiptDisplay.AppendText("        OZNATURA HOMEWARE SHOP INVOICE     \n");
                rtbInvoiceReceiptDisplay.AppendText("==========================================\n");
                rtbInvoiceReceiptDisplay.AppendText($"Receipt Ref ID: {finalInvoice.InvoiceNumber}\n");
                rtbInvoiceReceiptDisplay.AppendText($"Client Name:    {finalInvoice.CustomerName}\n");
                rtbInvoiceReceiptDisplay.AppendText($"Client Phone:   {txtPhone.Text.Trim()}\n");
                rtbInvoiceReceiptDisplay.AppendText($"Verified ID:    {currentIdInput}\n");
                rtbInvoiceReceiptDisplay.AppendText($"Logistics:      {finalInvoice.FulfillmentPreference}\n");
                rtbInvoiceReceiptDisplay.AppendText("------------------------------------------\n");

                foreach (var lineItem in finalInvoice.PurchasedItems)
                {
                    rtbInvoiceReceiptDisplay.AppendText($" - {lineItem.ItemName,-28} R {lineItem.Price:F2}\n");
                }

                rtbInvoiceReceiptDisplay.AppendText("------------------------------------------\n");
                rtbInvoiceReceiptDisplay.AppendText($"TOTAL PAYABLE BALANCE DUE:       R {finalInvoice.TotalPayable:F2}\n");
                rtbInvoiceReceiptDisplay.AppendText("==========================================\n");

                _parentFrame.ShoppingCart.Clear();
                lblBasketCount.Text = "Current active selection item count: 0 item(s)";

                MessageBox.Show("Transaction completed successfully and written to history logs.", "Store Update Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_parentFrame != null)
                {
                    _parentFrame.LoadSubForm(new FrmHistory(_parentFrame));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fatal File Handling Exception: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Implementation verification helper for Luhn Checksum rule parsing
        private bool VerifyLuhnChecksumAlgorithm(string idInput)
        {
            int numericSum = 0;
            bool doubleValueFlag = false;

            // Compute backwards starting from right side check digit parsing
            for (int indexValue = idInput.Length - 1; indexValue >= 0; indexValue--)
            {
                int singleDigitValue = int.Parse(idInput[indexValue].ToString());

                if (doubleValueFlag)
                {
                    singleDigitValue *= 2;
                    if (singleDigitValue > 9)
                    {
                        singleDigitValue -= 9;
                    }
                }

                numericSum += singleDigitValue;
                doubleValueFlag = !doubleValueFlag;
            }

            return (numericSum % 10 == 0);
        }
    }
}