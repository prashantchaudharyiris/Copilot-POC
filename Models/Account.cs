using System;

namespace DemoApp1.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public string Type { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; }
        public DateTime OpenedDate { get; set; }
        public string Status { get; set; }
        public string Branch { get; set; }
        public string IFSC { get; set; }
        public string SwiftCode { get; set; }
        public bool IsJoint { get; set; }
        public DateTime LastTransactionDate { get; set; }
    }
}