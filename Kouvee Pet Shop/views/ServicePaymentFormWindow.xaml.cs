using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.presenters;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ServicePaymentFormWindow.xaml
    /// </summary>
    public partial class ServicePaymentFormWindow : Window, Kouvee_Pet_Shop.contracts.TransactionServiceContract.View
    {
        ServiceTransaction serviceTransaction;
        SnackbarMessageQueue messageQueue;
        TransactionServicePresenter Presenter;
        ServicePaymentFormViewModel ViewModel = new ServicePaymentFormViewModel();
        public ServicePaymentFormWindow(ServiceTransaction serviceTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();
            this.serviceTransaction = serviceTransaction;
            this.messageQueue = messageQueue;
            this.DataContext = ViewModel;
            ViewModel.ServiceTransaction = serviceTransaction;
            if(serviceTransaction.member == null)
            {
                TotalDiscount_.Visibility = Visibility.Hidden;
            }
            new TransactionServicePresenter(this);
        }
        public class ServicePaymentFormViewModel : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;

            private double totalDiscount;
            private double totalPayment;
            private String keyword = "";
            private ServiceTransaction serviceTransaction = new ServiceTransaction();

            private Boolean isLoading = false;


            public double TotalDiscount { get => totalDiscount; set { totalDiscount = value; Onpropertychanged(); } }
            public double TotalPayment { get => totalPayment; set { totalPayment = value; Onpropertychanged(); } }
            public ServiceTransaction ServiceTransaction { get => serviceTransaction; set { serviceTransaction = value; Onpropertychanged(); } }

            public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
            public String Keyword { get => keyword; set { keyword = value; } }

            public void Onpropertychanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
        private async Task downloadNotaAsync()
        {
            ViewModel.IsLoading = true;
            String path = await Presenter.Nota(serviceTransaction.id);
            if (path != null)
            {
                messageQueue.Enqueue("Berhasil mencetak dokumen, disimpan pada : " + path);
                ViewModel.IsLoading = false;
                System.Diagnostics.Process.Start(path);
            }
            else
            {
                messageQueue.Enqueue("gagal mencetak nota");
                ViewModel.IsLoading = false;
            }


        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if(ViewModel.TotalDiscount + ViewModel.TotalPayment < serviceTransaction.total)
            {
                CultureInfo culture = CultureInfo.CreateSpecificCulture("id-ID");
                MessageBox.Show("Jumlah total diskon dan total pembayaran harus melebihi total transaksi " + String.Format(culture, "{0:C}", serviceTransaction.total), "Gagal!");
            }
            else
            {

                submitAsync();
                
            }
        }
        private async Task submitAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<ServiceTransaction> t = await Presenter.Pay(serviceTransaction.id, ViewModel.TotalPayment, ViewModel.TotalDiscount);
            if (t != null)
            {
                downloadNotaAsync();
                CultureInfo culture = CultureInfo.CreateSpecificCulture("id-ID");
                MessageBox.Show("Pembayaran berhasil, total kembalian: " + String.Format(culture, "{0:C}", ViewModel.TotalPayment+ViewModel.TotalDiscount-serviceTransaction.total), "Berhasil!");

                messageQueue.Enqueue("Berhasil Membayar");
                this.DialogResult = true;
            }
            else
            {
                messageQueue.Enqueue("Gagal Membayar");
            }
        }

        public void SetPresenter(TransactionServicePresenter presenter)
        {
            Presenter = presenter;
        }
    }
}
