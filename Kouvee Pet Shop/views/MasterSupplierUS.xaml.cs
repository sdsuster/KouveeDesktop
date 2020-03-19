using System;
using System.Collections.Generic;
using System.Linq;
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
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.presenters;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for MasterSupplierUS.xaml
    /// </summary>
    public partial class MasterSupplierUS : UserControl, SupplierContract.View, IOnAction
    {
        SupplierPresenter Presenter;
        MasterSupplierViewModel ViewModel = new MasterSupplierViewModel();

        public MasterSupplierUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new SupplierPresenter(this);
        }

        public void Add()
        {
            SupplierFormWindow mainWindow = new SupplierFormWindow(null, ViewModel.MessageQueue);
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

        public void SetPresenter(SupplierPresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<Supplier>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {
                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

        private void OnEdit(object sender, MouseButtonEventArgs e)
        {
            Supplier supplier = (Supplier)((FrameworkElement)e.Source).DataContext;

            SupplierFormWindow mainWindow = new SupplierFormWindow(supplier, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }
        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            Supplier supplier = (Supplier)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", supplier.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(supplier);
            }
            //SupplierFormWindow mainWindow = new SupplierFormWindow(supplier, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        }
        private async Task onDeleteAsync(Supplier supplier)
        {

            ViewModel.IsLoading = true;
            var obj = Presenter.Delete(supplier.id);
            if (obj != null)
            {
                ViewModel.List.Remove(supplier);
                Table.Items.Refresh();
                ViewModel.MessageQueue.Enqueue("Berhasil Menghapus Item");

            }
            else
            {
                ViewModel.MessageQueue.Enqueue("Gagal Menghapus Item");
            }
            ViewModel.IsLoading = false;
        }
    }
    public class MasterSupplierViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Supplier> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<Supplier> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
