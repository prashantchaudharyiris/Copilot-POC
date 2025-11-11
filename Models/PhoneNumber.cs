using System;

namespace DemoApp1.Models
{
    public class PhoneNumber
    {
        public string Type { get; set; }
        public string CountryCode { get; set; }
        public string Number { get; set; }
        public string Extension { get; set; }
        public bool IsPrimary { get; set; }
        public bool Verified { get; set; }
        public DateTime AddedDate { get; set; }
    }
}