using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.presenters;
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ProductTransactionUS.xaml
    /// </summary>
    public partial class ProductPaymentUS : UserControl, TransactionProductContract.View, IOnAction
    {
        TransactionProductPresenter Presenter;
        MasterProductPaymentViewModel ViewModel = new MasterProductPaymentViewModel();

        public SnackbarMessageQueue MessageQueue { get; private set; }

        public ProductPaymentUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new TransactionProductPresenter(this);
        }

        

        public void Search(String s)
        {
            ViewModel.Keyword = s;
            LoadAsync();
        }

        public void SetPresenter(TransactionProductPresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;



            BaseResponse<List<ProductTransaction>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {

                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

        private void OnEdit(object sender, MouseButtonEventArgs e)
        {
            ProductTransaction productPayment = (ProductTransaction)((FrameworkElement)e.Source).DataContext;

            ProductPaymentEditFormWindow mainWindow = new ProductPaymentEditFormWindow(productPayment, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }

        private void OnPay(object sender, MouseButtonEventArgs e)
        {
            DetailProductTransaction detailProduct = (DetailProductTransaction)((FrameworkElement)e.Source).DataContext;

            AddPaymentProductDialog mainWindow = new AddPaymentProductDialog(ViewModel.Obj.id, detailProduct.id, detailProduct.product, detailProduct.totalItem, true, this.MessageQueue);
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

        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            ProductTransaction transactionProduct = (ProductTransaction)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", transactionProduct.no),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No); ;
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(transactionProduct);
            }
        }
        private async Task onDeleteAsync(ProductTransaction transaction)
        {

            ViewModel.IsLoading = true;
            var obj = await Presenter.Delete(transaction.id);
            if (obj != null)
            {
                ViewModel.List.Remove(transaction);
                Table.Items.Refresh();
                ViewModel.MessageQueue.Enqueue("Berhasil Menghapus Item");

            }
            else
            {
                ViewModel.MessageQueue.Enqueue("Gagal Menghapus Item");
            }
            ViewModel.IsLoading = false;
        }

        private void Table_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        public void Add()
        {
            throw new NotImplementedException();
        }

        //private void Done_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        //{
        //    Procurement procurement = (Procurement)((FrameworkElement)e.Source).DataContext;
        //    MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin pemesanan telah datang? No PO: {0}", procurement.noPO),
        //            "Konfirmasi",
        //            MessageBoxButton.YesNo,
        //            MessageBoxImage.Question,
        //            MessageBoxResult.No); ;
        //    if (result == MessageBoxResult.Yes)
        //    {
        //        setDoneAsync(procurement);
        //    }

        //}
    }
    public class MasterProductPaymentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private ProductTransaction obj;
        private List<ProductTransaction> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public ProductTransaction Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<ProductTransaction> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
