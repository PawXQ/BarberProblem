using BarberProblem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberProblem.Contract
{
    internal class CustomerContract
    {
        internal interface ICustomerPresenter
        {
            void StartMission();
            void AddCustomer();
            void FetchCustomer();
            void StopMission();
        }
        internal interface ICustomerView
        {
            void RenderCustomers(List<CustomerDTO> customers);
        }
    }
}
