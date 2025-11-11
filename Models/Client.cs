using System;
using System.Collections.Generic;

namespace DemoApp1.Models
{
    public class Client
    {
        public string ClientId { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Nationality { get; set; }
        public string MaritalStatus { get; set; }
        public string Occupation { get; set; }
        public string Company { get; set; }
        public List<PhoneNumber> PhoneNumbers { get; set; }
        public List<Address> Addresses { get; set; }
        public List<Email> EmailAddresses { get; set; }
        public List<Account> Accounts { get; set; }
    }
}