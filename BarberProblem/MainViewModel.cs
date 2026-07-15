using BarberProblem.Models;
using BarberProblem.Presenter;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static BarberProblem.Contract.CustomerContract;

namespace BarberProblem
{
    internal class MainViewModel : ICustomerView
    {
        ICustomerPresenter customerPresenter;


        public ObservableCollection<CustomerDTO> WaitCustomers { get; set; } = new ObservableCollection<CustomerDTO>();
        public ObservableCollection<CustomerDTO> WorkCustomers { get; set; } = new ObservableCollection<CustomerDTO>();
        public Queue<CustomerDTO> WaitCustomersQueue = new Queue<CustomerDTO>();
        public ICommand AddCustomerCommand { get; set; }
        public ICommand FillCustomerCommand { get; set; }
        public ICommand RenderCustomerCommand { get; set; }

        public MainViewModel()
        {
            this.customerPresenter = new CustomerPresenter(this);



            for (int i = 0; i < 5; i++)
            {
                CustomerDTO waitSeatDTO = new CustomerDTO();
                waitSeatDTO.Name = $"Customer{i + 1}";
                WaitCustomers.Add(waitSeatDTO);
                WaitCustomersQueue.Enqueue(waitSeatDTO);
            }

            CustomerDTO workSeatDTO = new CustomerDTO();
            WorkCustomers.Add(workSeatDTO);


            this.AddCustomerCommand = new RelayCommand(AddCustomer, () => true);
            this.FillCustomerCommand = new RelayCommand(FillCustomer, () => true);
            this.RenderCustomerCommand = new RelayCommand(RenderCustomer, () => true);
        }

        public void RenderCustomer()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                WaitCustomers.Clear();
                foreach (var customerDTO in WaitCustomersQueue)
                {
                    WaitCustomers.Add(customerDTO);
                }
            });
        }

        private void AddCustomer()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                CustomerDTO waitCustomer = WaitCustomersQueue.FirstOrDefault(x => x.Status == "Empty");
                if (waitCustomer != null) { waitCustomer.Status = "Wait"; }
            });
        }

        private void FillCustomer()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (WaitCustomersQueue.Count == 0) return;
                if (WaitCustomersQueue.FirstOrDefault()?.Status == "Empty") return;
                CustomerDTO waitCustomer = WaitCustomersQueue.Dequeue();
                waitCustomer.Status = "Work";
                WorkCustomers[0] = waitCustomer;

                CustomerDTO newCustomer = new CustomerDTO();
                WaitCustomersQueue.Enqueue(newCustomer);

                WaitCustomers.Clear();
                foreach (var customerDTO in WaitCustomersQueue)
                {
                    WaitCustomers.Add(customerDTO);
                }
            });
        }

        public void RenderCustomers(List<CustomerDTO> customers)
        {
            throw new NotImplementedException();
        }
    }
}
