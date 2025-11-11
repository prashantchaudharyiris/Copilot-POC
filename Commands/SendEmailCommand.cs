using System;
using System.Collections.Generic;
using DemoApp1.Models;

namespace DemoApp1.Commands
{
    public class SendEmailCommand
    {
        public List<Email> Emails { get; set; }
        public string CorrelationId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}