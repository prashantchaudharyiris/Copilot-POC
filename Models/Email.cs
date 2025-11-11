using System;

namespace DemoApp1.Models
{
    public class Email
    {
        public string Type { get; set; }
        public string Address { get; set; }
        public bool IsPrimary { get; set; }
        public bool Verified { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime LastUsed { get; set; }
    }
}