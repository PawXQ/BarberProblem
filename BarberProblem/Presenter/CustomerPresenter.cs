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

        public Object Key = new object();

        AutoResetEvent AutoResetEvent = new AutoResetEvent(false);

        private int sn = 0;
        private const int WAITCUSTOMERLIMIT = 5;

        private CancellationTokenSource cts;

        public CustomerPresenter(ICustomerView customerView)
        {
            this.customerView = customerView;

            StartMission();
        }

        public bool AddCustomer()
        {
            lock (Key)
            {
                if (waitCustomersQueue.Count >= 5)
                {
                    return false;
                }

                Customer waitCustomer = new Customer();
                waitCustomer.Name = $"C{sn + 1}";
                waitCustomer.Status = "Wait";
                sn++;
                waitCustomersQueue.Enqueue(waitCustomer);
                this.AutoResetEvent.Set();

                if (cts != null)
                {
                    StopPrepare();
                }
                return true;
            }
        }

        public void FetchCustomer()
        {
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
            this.waitCustomersDTO.Clear();

            foreach (var waitCustomer in this.waitCustomersQueue)
            {
                CustomerDTO waitCustomerDTO = new CustomerDTO(waitCustomer);
                this.waitCustomersDTO.Add(waitCustomerDTO);
            }

            while (this.waitCustomersDTO.Count < WAITCUSTOMERLIMIT)
            {
                CustomerDTO waitCustomerDTO = new CustomerDTO();
                waitCustomerDTO.Name = "None";
                waitCustomerDTO.Status = "Empty";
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

            await Task.Delay(3000);
            this.WorkCustomer.Status = "Empty";
            this.BarberStatus = "Prepare";

            if (waitCustomersQueue.Count > 0)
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
