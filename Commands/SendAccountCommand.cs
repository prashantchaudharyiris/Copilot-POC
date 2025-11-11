using System;
using System.Collections.Generic;
using DemoApp1.Models;

namespace DemoApp1.Commands
{
    public class SendAccountCommand
    {
        public List<Account> Accounts { get; set; }
        public string CorrelationId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}