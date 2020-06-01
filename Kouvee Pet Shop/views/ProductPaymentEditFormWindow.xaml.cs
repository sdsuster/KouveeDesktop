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
using System.Windows.Shapes;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.presenters;
using MaterialDesignThemes.Wpf;


namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ProcurementFormWindow.xaml
    /// </summary>
    public partial class ProductPaymentEditFormWindow : Window, TransactionProductContract.View
    {
        MasterProductPaymentEditFormWindowViewModel ViewModel;
        TransactionProductPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ProductPaymentEditFormWindow(ProductTransaction productTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (productTransaction == null)
            {
                ViewModel = new MasterProductPaymentEditFormWindowViewModel()
                {
                    Obj = new ProductTransaction()
                };
            }
            else
            {


                ViewModel = new MasterProductPaymentEditFormWindowViewModel()
                {
                    Obj = productTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;
            Name.Text = ViewModel.Obj.name;
            Telp.Text = ViewModel.Obj.telp;

            new TransactionProductPresenter(this);

        }

        public void SetPresenter(TransactionProductPresenter presenter)
        {
            this.Presenter = presenter;

            ViewModel.IsLoading = true;
            loadProductList();
        }

        private async Task loadProductList()
        {

            ViewModel.IsLoading = true;
            BaseResponse<ProductTransaction> res = await Presenter.Get(ViewModel.Obj.id);
            if (res != null)
            {
                ViewModel.Obj.detailProductTransactionList = res.data.detailProductTransactionList;
                ViewModel.Obj.CalcSubtotal();
                Table.ItemsSource = null;
                Table.ItemsSource = ViewModel.Obj.detailProductTransactionList;
                ViewModel.IsLoading = false;
                //if (res.data.noPO == null || res.data.noPO == "")
                //{
                //    AddItem.IsEnabled = true;
                //}
                //else
                //{
                //    AddItem.IsEnabled = false;
                //}
                ViewModel.Total = res.data.total;
            }

        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            //ViewModel.IsLoading = true;
            //if (ViewModel.Obj.no == null || ViewModel.Obj.no == "")
            //{
            //    BaseResponse<Procurement> res = await Presenter.Confirm(ViewModel.Obj.id);
            //    if (res != null)
            //    {
            //        String path = await Presenter.GetReport(ViewModel.Obj.id);
            //        if (path != null)
            //        {
            //            this.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
            //            ViewModel.IsLoading = false;
            //            System.Diagnostics.Process.Start(path);
            //        }
            //        else
            //        {
            //            this.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
            //            ViewModel.IsLoading = false;
            //        }

            //    }
            //    else
            //    {
            //        this.MessageQueue.Enqueue("Gagal melakukan konfirmasi");

            //        ViewModel.IsLoading = false;
            //    }
            //}
            //else
            //{
            //    String path = await Presenter.GetReport(ViewModel.Obj.id);
            //    if (path != null)
            //    {
            //        this.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
            //        ViewModel.IsLoading = false;
            //        try
            //        {
            //            System.Diagnostics.Process.Start(path);
            //        }catch(Exception e)
            //        {
            //            Console.WriteLine(e.Message);
            //        }
            //    }
            //    else
            //    {
            //        this.MessageQueue.Enqueue("Gagal mencetak dokumen");
            //        ViewModel.IsLoading = false;
            //    }
            //}

        }


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            //AddProductProcurementDialog mainWindow = new AddProductProcurementDialog(ViewModel.Obj, this.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    //mainWindow.Close();
            //    //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    loadProcurementList();
            //}
            //else
            //{
            //    loadProcurementList();
            //}
        }


        private void Edit_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            DetailProductTransaction detailProduct = (DetailProductTransaction)((FrameworkElement)e.Source).DataContext;

            AddProductPaymentTotalItemDialog mainWindow = new AddProductPaymentTotalItemDialog(ViewModel.Obj.id, detailProduct.id, detailProduct.product, detailProduct.totalItem, true, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                loadProductList();
            }
            else
            {
                loadProductList();
            }
        }

        private void Delete_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            DetailProcurement detailProcurement = (DetailProcurement)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0} dari transaksi", detailProcurement.product.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                DeleteAsync(detailProcurement);
            }
        }
        private async Task DeleteAsync(DetailProcurement detailProcurement)
        {
            //ViewModel.IsLoading = true;
            //BaseResponse<DetailProcurement> res = await Presenter.DeleteItem(detailProcurement.id);
            //if (res != null)
            //{
            //    MessageQueue.Enqueue("Berhasil Menghapus Item");
            //    loadProcurementList();
            //    ViewModel.IsLoading = false;
            //}
            //else
            //{
            //    MessageQueue.Enqueue("Gagal Menambah Item");
            //    ViewModel.IsLoading = false;
            //}
        }
    }


    public class MasterProductPaymentEditFormWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ProductTransaction obj;
        List<Product> products = new List<Product>();
        private List<Supplier> suppliers;

        private Boolean isLoading = false;
        public List<DetailProductTransaction> detailList;

        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();

        public double total;
        public ProductTransaction Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public List<Product> Products { get => products; set { products = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public List<DetailProductTransaction> DetailList { get => detailList; set { detailList = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
