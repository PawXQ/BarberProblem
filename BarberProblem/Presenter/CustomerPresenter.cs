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

        private ConcurrentQueue<Customer> waitCustomersQueue = new ConcurrentQueue<Customer>();
        private List<Customer> waitCustomers = new List<Customer>();
        private Customer WorkCustomer = new Customer();

        private List<CustomerDTO> waitCustomersDTO = new List<CustomerDTO>();

        public CustomerPresenter(ICustomerView customerView)
        {
            this.customerView = customerView;

            for (int i = 0; i < 5; i++)
            {
                Customer waitCustomer = new Customer();
                waitCustomers.Add(waitCustomer);
                waitCustomersQueue.Enqueue(waitCustomer);
            }
        }

        public bool AddCustomer()
        {
            Customer customer = waitCustomers.FirstOrDefault(x => x.Status == "Empty");
            if (customer != null)
            {
                customer.Status = "Wait";
                return true;
            }

            return false;
        }

        public void FetchCustomer()
        {
            this.waitCustomersDTO.Clear();
            CustomerDTOTranslate();
            this.customerView.RenderWaitCustomers(this.waitCustomersDTO);
            this.customerView.RenderWorkCustomer(this.WorkCustomer.Status);
        }

        public void StartMission()
        {
            throw new NotImplementedException();
        }

        public void StopMission()
        {
            throw new NotImplementedException();
        }

        private void CustomerDTOTranslate()
        {
            foreach (var waitCustomer in this.waitCustomers)
            {
                CustomerDTO waitCustomerDTO = new CustomerDTO(waitCustomer);
                this.waitCustomersDTO.Add(waitCustomerDTO);
            }
        }
    }
}
