using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BarberProblem.Models
{
    internal class Customer
    {
        private string _status = "Empty";
        public string Status { get => _status; set => _status = value; }
        public string Name { get; set; }
    }
}
