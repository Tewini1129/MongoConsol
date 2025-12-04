using System;
using System.Collections.Generic;
using System.Text;

namespace MongoConsol.Models
{
    public class Adress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode{get;set;}
        public Adress(string street, string city, string state, string zipCode)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = zipCode;

        }
    }
}
