// =========================================================
// Student Name: Oznacia Khuthadzo Netshifhefhe
// Module Code: ICT2611 
// Student Number: 12433225
// =========================================================
using System;
using System.Collections.Generic;
using System.IO;

namespace OzNaturaHomeware.Models
{
    public static class OrderHistoryManager
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orders.txt");

        public static void SaveOrderToFile(Invoice invoice)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath, true))
                {
                    // Delimits elements safely with the '|' token for matrix rows compilation
                    writer.WriteLine($"{invoice.InvoiceNumber}|{invoice.OrderDate:yyyy-MM-dd}|{invoice.CustomerName}|{invoice.ContactEmail}|{invoice.FulfillmentPreference}|{invoice.TotalPayable:F2}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("File Storage Engine Failure: " + ex.Message);
            }
        }

        public static List<string[]> ReadPurchaseHistory()
        {
            List<string[]> historyLogMatrix = new List<string[]>();

            if (!File.Exists(FilePath)) return historyLogMatrix;

            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string dataRowLine;
                    while ((dataRowLine = reader.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(dataRowLine))
                        {
                            string[] extractedDataTokens = dataRowLine.Split('|');
                            historyLogMatrix.Add(extractedDataTokens);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("File Retrieval Engine Failure: " + ex.Message);
            }

            return historyLogMatrix;
        }
    }
}