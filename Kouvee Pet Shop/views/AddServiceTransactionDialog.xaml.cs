using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.presenters;
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;


namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ProductFormWindow.xaml
    /// </summary>
    public partial class AddServiceTransactionDialog : Window, ServicePriceContract.View
    {
        AddServiceTransactionDialogViewModel ViewModel;
        ServicePricePresenter Presenter;
        TransactionServicePresenter TransactionServicePresenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AddServiceTransactionDialog(ServiceCart serviceTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (serviceTransaction == null)
            {
                ViewModel = new AddServiceTransactionDialogViewModel()
                {
                    Obj = new ServiceCart()
                };
            }
            else
            {
                ViewModel = new AddServiceTransactionDialogViewModel()
                {
                    Obj = serviceTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;
            TransactionServicePresenter = new TransactionServicePresenter(null);

            new ServicePricePresenter(this);

        }

        public void SetPresenter(ServicePricePresenter presenter)
        {
            this.Presenter = presenter;

            loadServiceList();
        }

        private async Task loadServiceList()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<ServicePrice>> res = await Presenter.LoadByAnimal(ViewModel.Obj.animal.id, "");
            if (res != null)
            {
                ViewModel.ServicePrices = res.data;

                ViewModel.IsLoading = false;
            }
            else
            {

                ViewModel.IsLoading = false;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {

            //if (ViewModel.picBuf.Equals("") && !editMode)
            //{
            //    MessageBox.Show("Gambar tidak boleh kosong");
            //    return;
            //}
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {

            
        }

        private void AddItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            ServicePrice servicePrice = (ServicePrice)((FrameworkElement)e.Source).DataContext;

            AddServiceTransactionTotalItemDialog mainWindow = new AddServiceTransactionTotalItemDialog(servicePrice, 1, false, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
                //LoadAsync();
                //loadProductList();
            }
            else
            {

            }
        }
    }

    public class AddServiceTransactionDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServiceCart obj;

        List<ServicePrice> servicePrices = new List<ServicePrice>();

        private Boolean isLoading = false;

        public string picBuf = "";


        public ServiceCart Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<ServicePrice> ServicePrices { get => servicePrices; set { servicePrices = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
