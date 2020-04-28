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
    public partial class ProductTransactionUS : UserControl, TransactionProductContract.View, IOnAction
    {
        TransactionProductPresenter Presenter;
        MasterProductTransactionViewModel ViewModel = new MasterProductTransactionViewModel();

        public ProductTransactionUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new TransactionProductPresenter(this);
        }

        public void Add()
        {
            ProductTransactionCartWindow mainWindow = new ProductTransactionCartWindow(null, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                ViewModel.MessageQueue.Enqueue("Berhasil Menambah Item");
                LoadAsync();
            }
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
            ProductTransaction productTransaction = (ProductTransaction)((FrameworkElement)e.Source).DataContext;

            ProductTransactionEditFormWindow mainWindow = new ProductTransactionEditFormWindow(productTransaction, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }

        //private void OnDelete(object sender, MouseButtonEventArgs e)
        //{
        //    ProductTransaction transactionProduct = (ProductTransaction)((FrameworkElement)e.Source).DataContext;
        //    MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", transactionProduct.no),
        //            "Konfirmasi",
        //            MessageBoxButton.YesNo,
        //            MessageBoxImage.Question,
        //            MessageBoxResult.No); ;
        //    if (result == MessageBoxResult.Yes)
        //    {
        //        onDeleteAsync(transactionProduct);
        //    }
        //    //AnimalFormWindow mainWindow = new AnimalFormWindow(animal, ViewModel.MessageQueue);
        //    //if (mainWindow.ShowDialog() == true)
        //    //{
        //    //    mainWindow.Close();
        //    //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
        //    //    LoadAsync();
        //    //}

        //}
        //private async Task onDeleteAsync(ProductTransaction transaction)
        //{

        //    ViewModel.IsLoading = true;
        //    var obj = await Presenter.Delete(transaction.id);
        //    if (obj != null)
        //    {
        //        ViewModel.List.Remove(transaction);
        //        Table.Items.Refresh();
        //        ViewModel.MessageQueue.Enqueue("Berhasil Menghapus Item");

        //    }
        //    else
        //    {
        //        ViewModel.MessageQueue.Enqueue("Gagal Menghapus Item");
        //    }
        //    ViewModel.IsLoading = false;
        //}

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
    public class MasterProductTransactionViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<ProductTransaction> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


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
