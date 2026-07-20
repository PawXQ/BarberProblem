using BarberProblem.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static BarberProblem.Contract.CustomerContract;

namespace BarberProblem.Presenter
{
    internal class CustomerPresenter : ICustomerPresenter
    {
        ICustomerView customerView;

        private ConcurrentQueue<Customer> waitCustomersQueue = new ConcurrentQueue<Customer>();
        private Customer WorkCustomer = new Customer();
        private string BarberStatus = "Sleep";

        private List<CustomerDTO> waitCustomersDTO = new List<CustomerDTO>();

        AutoResetEvent AutoResetEvent = new AutoResetEvent(false);

        private int sn = 0;

        private CancellationTokenSource cts;

        public CustomerPresenter(ICustomerView customerView)
        {
            this.customerView = customerView;

            for (int i = 0; i < 5; i++)
            {
                Customer waitCustomer = new Customer();
                waitCustomer.Name = $"C{sn + 1}";
                sn++;
                waitCustomersQueue.Enqueue(waitCustomer);
            }

            StartMission();
        }

        public bool AddCustomer()
        {
            Customer customer = waitCustomersQueue.FirstOrDefault(x => x.Status == "Empty");
            if (customer != null)
            {
                customer.Status = "Wait";
                this.AutoResetEvent.Set();
                if (cts != null)
                {
                    StopPrepare();
                }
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
            this.customerView.RenderBarberStatus(this.BarberStatus);
        }

        public void StartMission()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    AutoResetEvent.WaitOne();



                    await GetOverHere();


                }
            });
        }

        private void CustomerDTOTranslate()
        {
            foreach (var waitCustomer in this.waitCustomersQueue)
            {
                CustomerDTO waitCustomerDTO = new CustomerDTO(waitCustomer);
                this.waitCustomersDTO.Add(waitCustomerDTO);
            }
        }

        private async Task GetOverHere()
        {
            if (this.BarberStatus == "Sleep")
            {
                this.BarberStatus = "Prepare";
                await Task.Delay(3000);
            }

            if (waitCustomersQueue.TryDequeue(out Customer waitCustomer)) { this.WorkCustomer = waitCustomer; }

            this.WorkCustomer.Status = $"{this.WorkCustomer.Name} Work";
            this.BarberStatus = "Busy";

            Customer newWaitCustomer = new Customer();
            newWaitCustomer.Name = $"C{sn + 1}";
            sn++;
            waitCustomersQueue.Enqueue(newWaitCustomer);

            await Task.Delay(3000);
            this.WorkCustomer.Status = "Empty";
            this.BarberStatus = "Prepare";

            if (waitCustomersQueue.FirstOrDefault().Status == "Wait")
            {
                AutoResetEvent.Set();
                return;
            }

            if (this.BarberStatus == "Prepare")
            {
                try
                {
                    cts = new CancellationTokenSource();
                    await Task.Delay(3000, this.cts.Token);
                    if (cts.IsCancellationRequested)
                    {
                        cts = null;
                        return;
                    }
                    cts = null;
                    this.BarberStatus = "Sleep";
                }
                catch (OperationCanceledException)
                {
                    Debug.WriteLine("Baber sleep interrupt.");
                }
            }
        }

        public void StopPrepare()
        {
            cts.Cancel();
        }
    }
}
