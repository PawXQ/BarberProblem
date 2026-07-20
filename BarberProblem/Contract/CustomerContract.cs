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
            bool AddCustomer();
            void FetchCustomer();
            void StopPrepare();
        }

        internal interface ICustomerView
        {
            void RenderWaitCustomers(List<CustomerDTO> waitCustomers);
            void RenderWorkCustomer(string Status);
            void RenderBarberStatus(string Status);
        }
    }
}
