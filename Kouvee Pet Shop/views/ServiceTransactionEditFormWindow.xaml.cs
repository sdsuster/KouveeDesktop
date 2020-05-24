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
    public partial class ServiceTransactionEditFormWindow : Window, TransactionServiceContract.View
    {
        MasterServiceTransactionEditFormWindowViewModel ViewModel;
        TransactionServicePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ServiceTransactionEditFormWindow(ServiceTransaction serviceTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (serviceTransaction == null)
            {
                ViewModel = new MasterServiceTransactionEditFormWindowViewModel()
                {
                    Obj = new ServiceTransaction()
                };
            }
            else
            {


                ViewModel = new MasterServiceTransactionEditFormWindowViewModel()
                {
                    Obj = serviceTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;
            Name.Text = ViewModel.Obj.name;
            Telp.Text = ViewModel.Obj.telp;

            new TransactionServicePresenter(this);

        }

        public void SetPresenter(TransactionServicePresenter presenter)
        {
            this.Presenter = presenter;

            ViewModel.IsLoading = true;
            loadProcurementList();
        }

        private async Task loadProcurementList()
        {
            ViewModel.IsLoading = true;
            BaseResponse<ServiceTransaction> res = await Presenter.Get(ViewModel.Obj.id);
            if (res != null)
            {
                ViewModel.Obj.detailServiceTransactionList = res.data.detailServiceTransactionList;
                ViewModel.Obj.CalcSubtotal();
                Table.ItemsSource = null;
                Table.ItemsSource = ViewModel.Obj.detailServiceTransactionList;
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

            DetailProcurement detailProcurement = (DetailProcurement)((FrameworkElement)e.Source).DataContext;

            AddProductProcurementTotalItemDialog mainWindow = new AddProductProcurementTotalItemDialog(ViewModel.Obj.id,detailProcurement.id, detailProcurement.product, detailProcurement.totalItem, true, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                loadProcurementList();
            }
            else
            {
                loadProcurementList();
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


    public class MasterServiceTransactionEditFormWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServiceTransaction obj;
        private List<AnimalType> animalTypes;
        private List<AnimalSize> animalSizes;
        private List<Service> services;
        private List<Supplier> suppliers;

        private Boolean isLoading = false;
        public List<DetailServiceTransaction> detailList;


        public double total;
        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public ServiceTransaction Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public List<AnimalType> AnimalTypes { get => animalTypes; set { animalTypes = value; Onpropertychanged(); } }
        public List<AnimalSize> AnimalSizes { get => animalSizes; set { animalSizes = value; Onpropertychanged(); } }
        public List<Service> Services { get => services; set { services = value; Onpropertychanged(); } }
        public List<DetailServiceTransaction> DetailList { get => detailList; set { detailList = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
