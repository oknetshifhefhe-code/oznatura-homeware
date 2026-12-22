// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Collections.Generic;

namespace OzNaturaHomeware.Models
{
    public class Invoice
    {
        public string InvoiceNumber { get; private set; }
        public string CustomerName { get; set; }
        public string ContactEmail { get; set; }
        public string FulfillmentPreference { get; set; }
        public List<Product> PurchasedItems { get; set; }
        public decimal TotalPayable { get; private set; }
        public DateTime OrderDate { get; private set; }

        // Overloaded constructor to accept the exact calculated final total from FrmShop
        public Invoice(string name, string email, string preference, List<Product> items, decimal calculatedFinalTotal)
        {
            CustomerName = name;
            ContactEmail = email;
            FulfillmentPreference = preference;
            PurchasedItems = items;
            OrderDate = DateTime.Now;
            InvoiceNumber = "OZ-" + OrderDate.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            // Map the total directly to preserve packaging and delivery service values
            TotalPayable = calculatedFinalTotal;
        }

        // Keep original constructor as fallback to maintain flawless compilation across references
        public Invoice(string name, string email, string preference, List<Product> items)
        {
            CustomerName = name;
            ContactEmail = email;
            FulfillmentPreference = preference;
            PurchasedItems = items;
            OrderDate = DateTime.Now;
            InvoiceNumber = "OZ-" + OrderDate.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            TotalPayable = 0;
            if (PurchasedItems != null)
            {
                foreach (var item in PurchasedItems)
                {
                    TotalPayable += item.Price;
                }
            }
        }
    }
}