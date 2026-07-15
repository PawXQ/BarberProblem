using BarberProblem.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BarberProblem.Contract.CustomerContract;

namespace BarberProblem.Presenter
{
    internal class CustomerPresenter : ICustomerPresenter
    {
        ICustomerView customerView;

        private ConcurrentQueue<Customer> WaitCustomersQueue = new ConcurrentQueue<Customer>();
        private ConcurrentBag<Customer> WaitCustomers = new ConcurrentBag<Customer>();
        private ConcurrentBag<Customer> WorkCustomers = new ConcurrentBag<Customer>();

        public CustomerPresenter(ICustomerView customerView)
        {
            this.customerView = customerView;
        }

        public void AddCustomer()
        {
            Customer customer = new Customer();
            WaitCustomersQueue.Enqueue(customer);
        }

        public void FetchCustomer()
        {

        }

        public void StartMission()
        {
            throw new NotImplementedException();
        }

        public void StopMission()
        {
            throw new NotImplementedException();
        }
    }
}
