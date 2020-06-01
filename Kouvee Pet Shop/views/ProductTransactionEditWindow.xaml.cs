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
    public partial class ProductTransactionEditWindow : Window, TransactionProductContract.View
    {
        ProductTransactionEditWindowViewModel ViewModel;
        TransactionProductPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ProductTransactionEditWindow(ProductTransaction productTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            productTransaction.CalcSubtotal();
            if (productTransaction == null)
            {
                ViewModel = new ProductTransactionEditWindowViewModel()
                {
                    Obj = new ProductTransaction()
                };
            }
            else
            {

                ViewModel = new ProductTransactionEditWindowViewModel()
                {
                    Obj = productTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new TransactionProductPresenter(this);

        }

        public void SetPresenter(TransactionProductPresenter presenter)
        {
            this.Presenter = presenter;
            if (ViewModel.Obj.animal == null) return;
            User user = ViewModel.Obj.animal.user;
            if (user != null)
            {
                ViewModel.Obj.address = user.address;
                ViewModel.Obj.telp = user.telephone;
                ViewModel.Obj.birthDate = user.birthDate;
                ViewModel.Obj.name = user.name;
            }


        }
        private async Task loadProcurementList()
        {
            //if (res != null)
            //{
                //ViewModel.Obj = res.data;
                //ViewModel.Obj.CalcSubtotal();
                //Table.ItemsSource = null;
                //Table.ItemsSource = ViewModel.Obj.productCarts;
                //ViewModel.IsLoading = false;
                //if (ViewModel.Animals != null && ViewModel.Obj.animal != null)
                //{
                //    foreach (Animal s in ViewModel.Animals)
                //    {
                //        if (s.id == ViewModel.Obj.animal.id)
                //        {
                //            ViewModel.Obj.animal = s;
                //            AnimalComboBox.SelectedItem = s;
                //        }
                //    }
                //}
                //if (res.data.productCarts.Count == 0)
                //{
                //    Submit.IsEnabled = false;
                //}
                //else
                //{
                //    Submit.IsEnabled = true;
                //}
                
                //ViewModel.Total = 0;
                //foreach (DetailProductCart detailProductCart in ViewModel.Obj.productCarts)
                //{
                //    ViewModel.Total += detailProductCart.subTotal;
                //}
            //}
            
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<ProductTransaction> res = await Presenter.Confirm();
            if (res != null)
            {

                this.MessageQueue.Enqueue("Berhasil melakukan pemesanan.");

                this.DialogResult = true;
            }
            else
            {
                this.MessageQueue.Enqueue("Gagal melakukan konfirmasi");

                ViewModel.IsLoading = false;
            }

        }


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            
        }


        private void Edit_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            DetailProductTransaction detailProductCart = (DetailProductTransaction)((FrameworkElement)e.Source).DataContext;

            EditProductTransactionTotalItemDialog mainWindow = new EditProductTransactionTotalItemDialog(ViewModel,detailProductCart.id, detailProductCart.product, detailProductCart.totalItem, true, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                loadProcurementList();

                if (ViewModel.Obj.animal == null) return;
                User user = ViewModel.Obj.animal.user;
                if (user != null)
                {
                    ViewModel.Obj.address = user.address;
                    ViewModel.Obj.telp = user.telephone;
                    ViewModel.Obj.birthDate = user.birthDate;
                    ViewModel.Obj.name = user.name;
                }
            }
            else
            {
                loadProcurementList();
            }
        }

        private void Delete_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            DetailProductTransaction detailProductCart = (DetailProductTransaction)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0} dari transaksi", detailProductCart.product.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                DeleteAsync(detailProductCart);

            }
        }
        private async Task DeleteAsync(DetailProductTransaction detailProductCart)
        {
            ViewModel.IsLoading = true;
            BaseResponse<ProductTransaction> res = await Presenter.DeletePostProduct(detailProductCart.id);
            if (res != null)
            {
                MessageQueue.Enqueue("Berhasil Menghapus Item");
                ViewModel.Obj.detailProductTransactionList = res.data.detailProductTransactionList;
                res.data.CalcSubtotal();
                ViewModel.IsLoading = false;
            }
            else
            {
                MessageQueue.Enqueue("Gagal Menghapus Item");
                ViewModel.IsLoading = false;
            }
        }

        private void SaveCustomer_Click(object sender, RoutedEventArgs e)
        {
            SaveCustomerAsync();
        }

        private async void SaveCustomerAsync()
        {

        }

        private void AnimalComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel.Obj.animal == null) return;
            User user = ViewModel.Obj.animal.user;
            if (user != null)
            {

                Address.Text = user.address;
                Telephone.Text = user.telephone;
                BirthDate.SelectedDate = user.birthDate;
                Name.Text  = user.name;

            }
            
        }
    }


    public class ProductTransactionEditWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ProductTransaction obj;

        private List<Supplier> suppliers;

        private Boolean isLoading = false;
        public List<DetailProductTransaction> detailList;
        public List<Animal> animals;


        public double total;
        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public ProductTransaction Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public List<DetailProductTransaction> DetailList { get => detailList; set { detailList = value; Onpropertychanged(); } }
        public List<Animal> Animals { get => animals; set { animals = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
