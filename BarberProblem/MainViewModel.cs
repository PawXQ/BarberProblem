using BarberProblem.Models;
using BarberProblem.Presenter;
using BarberProblem.Test;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static BarberProblem.Contract.CustomerContract;

namespace BarberProblem
{
    internal class MainViewModel : ICustomerView, INotifyPropertyChanged
    {
        ICustomerPresenter customerPresenter;

        private ObservableCollection<CustomerDTO> _waitCustomers { get; set; } = new ObservableCollection<CustomerDTO>();
        public ObservableCollection<CustomerDTO> WaitCustomers
        {
            get => _waitCustomers;
            set
            {
                _waitCustomers = value;
                OnPropertyChanged(nameof(WaitCustomers));
            }
        }

        private string _workCustomerText = "Empty";
        public string WorkCustomerText
        {
            get => _workCustomerText;
            set
            {
                _workCustomerText = value;
                OnPropertyChanged(nameof(WorkCustomerText));
            }
        }

        private string _barberStatusText = "Sleep";
        public string BarberStatusText
        {
            get => _barberStatusText;
            set
            {
                _barberStatusText = value;
                OnPropertyChanged(nameof(BarberStatusText));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ICommand AddCustomerCommand { get; set; }
        public ICommand TestCustomerCommand { get; set; }
        public ICommand RenderCustomerCommand { get; set; }

        public System.Threading.Timer FetchCustomerTimer;

        public MainViewModel()
        {
            this.customerPresenter = new CustomerPresenter(this);

            this.AddCustomerCommand = new RelayCommand(AddCustomer, () => true);
            this.TestCustomerCommand = new RelayCommand(BtnTest_Click, () => true);
            this.RenderCustomerCommand = new RelayCommand(RenderCustomer, () => true);

            this.FetchCustomerTimer = new System.Threading.Timer(FetchCustomer, null, 0, 1000);
        }

        public void FetchCustomer(object state)
        {
            this.customerPresenter.FetchCustomer();
        }

        public void RenderCustomer()
        {
            //this.customerPresenter.FetchCustomer();
        }

        private void AddCustomer()
        {
            bool result = this.customerPresenter.AddCustomer();

            if (!result)
            {
                MessageBox.Show($"Customer Filled.");
            }
        }

        private void FillCustomer()
        {

        }

        public void RenderWaitCustomers(List<CustomerDTO> waitCustomers)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                this.WaitCustomers = new ObservableCollection<CustomerDTO>(waitCustomers);
            });
        }

        public void RenderWorkCustomer(string Status)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                this.WorkCustomerText = Status;
            });
        }

        public void RenderBarberStatus(string Status)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                this.BarberStatusText = Status;
            });
        }

        private async void BtnTest_Click()
        {
            // 假設 presenter 是你已經實作並綁定好 View 的 ICustomerPresenter 實例
            var tester = new BarberConcurrencyTester(customerPresenter);
            //await tester.RunExtremeScenarioAsync();
            //await tester.RunIntermittentScenarioAsync();
            //await tester.RunEmptyFetchScenarioAsync();
            await tester.RunProducerConsumerClashAsync();
        }
    }
}
