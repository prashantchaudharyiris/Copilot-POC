using System;
using DemoApp1.Models;

namespace DemoApp1.Commands
{
    public class SendClientCommand
    {
        public Client Client { get; set; }
        public string CorrelationId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}