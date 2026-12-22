// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;

namespace OzNaturaHomeware.Models
{
    public class Product
    {
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Material { get; set; }
        public decimal Price { get; set; }
        public string Condition { get; set; }

        public int SelectedQuantity { get; set; } = 1;

        public decimal LineSubtotal
        {
            get { return Price * SelectedQuantity; }
        }

        public Product(string name, string category, string material, decimal price, string condition)
        {
            ItemName = name;
            Category = category;
            Material = material;
            Price = price;
            Condition = condition;
        }

        public override string ToString()
        {
            return $"{ItemName} ({Material}) - R {Price:F2}";
        }
    }
}