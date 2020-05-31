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
    public partial class ServiceTransactionCartWindow : Window, TransactionServiceContract.View
    {
        ServiceTransactionCartWindowViewModel ViewModel;
        TransactionServicePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ServiceTransactionCartWindow(ServiceCart serviceTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (serviceTransaction == null)
            {
                ViewModel = new ServiceTransactionCartWindowViewModel()
                {
                    Obj = new ServiceCart()
                };
            }
            else
            {


                ViewModel = new ServiceTransactionCartWindowViewModel()
                {
                    Obj = serviceTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new TransactionServicePresenter(this);

        }

        public void SetPresenter(TransactionServicePresenter presenter)
        {
            this.Presenter = presenter;

            ViewModel.IsLoading = true;
            loadProcurementList();
            loadAnimalList();
        }
        private async Task loadAnimalList()
        {
            BaseResponse<List<Animal>> ress = await Presenter.LoadAnimal();
            if (ress != null)
            {
                ViewModel.Animals = ress.data;
                if (ViewModel.Obj.animal != null)
                {
                    foreach (Animal s in ress.data)
                    {
                        if (s.id == ViewModel.Obj.animal.id)
                        {
                            ViewModel.Obj.animal = s;
                            AnimalComboBox.SelectedItem = s;
                        }
                    }
                }
            }
        }
        private async Task loadProcurementList()
        {
            ViewModel.IsLoading = true;
            BaseResponse<ServiceCart> res = await Presenter.GetCart();
            if (res != null)
            {
                ViewModel.Obj = res.data;
                ViewModel.Obj.CalcSubtotal();
                Table.ItemsSource = null;
                Table.ItemsSource = ViewModel.Obj.serviceCarts;
                ViewModel.IsLoading = false;
                if (ViewModel.Animals != null && ViewModel.Obj.animal != null)
                {
                    foreach (Animal s in ViewModel.Animals)
                    {
                        if (s.id == ViewModel.Obj.animal.id)
                        {
                            ViewModel.Obj.animal = s;
                            AnimalComboBox.SelectedItem = s;
                        }
                    }
                }
                if (res.data.serviceCarts.Count == 0)
                {
                    Submit.IsEnabled = false;
                }
                else
                {
                    Submit.IsEnabled = true;
                }
                if (ViewModel.Obj.animal == null) return;
                User user = ViewModel.Obj.animal.user;
                if (user != null)
                {

                    Address.Text = user.address;
                    Telephone.Text = user.telephone;
                    BirthDate.SelectedDate = user.birthDate;
                    Name.Text = user.name;

                }
                else
                {

                    Address.Text = ViewModel.Obj.address;
                    Telephone.Text = ViewModel.Obj.telephone;
                    BirthDate.SelectedDate = ViewModel.Obj.birthDate;
                    Name.Text = ViewModel.Obj.name;
                }
                ViewModel.Total = 0;
                foreach (DetailServiceCart detailServiceCart in ViewModel.Obj.serviceCarts)
                {
                    ViewModel.Total += detailServiceCart.subTotal;
                }
            }
            
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalComboBox.SelectedItem == null)
            {
                MessageBox.Show("Hewan tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<ServiceTransaction> res = await Presenter.Confirm();
            if (res != null)
            {

                this.MessageQueue.Enqueue("Berhasil melakukan pemesanan.");
                ViewModel.IsLoading = false;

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
            AddServiceTransactionDialog mainWindow = new AddServiceTransactionDialog(ViewModel.Obj, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
                loadProcurementList();
            }
            else
            {
                loadProcurementList();
            }
        }


        private void Edit_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            DetailServiceCart detailServiceCart = (DetailServiceCart)((FrameworkElement)e.Source).DataContext;

            AddServiceTransactionTotalItemDialog mainWindow = new AddServiceTransactionTotalItemDialog(detailServiceCart.servicePrice, detailServiceCart.totalItem, true, this.MessageQueue);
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
            DetailServiceCart detailServiceCart = (DetailServiceCart)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0} dari transaksi", detailServiceCart.servicePrice.service.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                DeleteAsync(detailServiceCart);
            }
        }
        private async Task DeleteAsync(DetailServiceCart detailServiceCart)
        {
            ViewModel.IsLoading = true;
            BaseResponse<ServiceCart> res = await Presenter.DeleteService(detailServiceCart.servicePrice.id);
            if (res != null)
            {
                MessageQueue.Enqueue("Berhasil Menghapus Item");
                loadProcurementList();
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
            if (ViewModel.Obj.animal == null)
            {
                MessageBox.Show("Field hewan tidak boleh kosong.");
                return;
            }
            else if (ViewModel.Obj.animal.user == null)
            {
                if(ViewModel.Obj.name == null || ViewModel.Obj.name == "")
                {
                    MessageBox.Show("Field nama tidak boleh kosong.");
                    return;
                }
                else if (ViewModel.Obj.address == null || ViewModel.Obj.address == "")
                {
                    MessageBox.Show("Field alamat tidak boleh kosong.");
                    return;
                }
                else if (ViewModel.Obj.telephone == null || ViewModel.Obj.telephone == "")
                {
                    MessageBox.Show("Field telepon tidak boleh kosong.");
                    return;
                }
                else if (ViewModel.Obj.birthDate == null )
                {
                    MessageBox.Show("Field tanggal lahir tidak boleh kosong.");
                    return;
                }
            }
            SaveCustomerAsync();
        }

        private async void SaveCustomerAsync()
        {
            ViewModel.IsLoading = true;

            BaseResponse<ServiceCart> serviceCart = await Presenter.SaveAnimal(ViewModel.Obj.animal);
            if(serviceCart != null)
            {
                if(serviceCart.data.animal.user == null)
                {
                    BaseResponse<ServiceCart> res2 = await Presenter.SaveNonCustomer(new User() { 
                        name = ViewModel.Obj.name,
                        address = ViewModel.Obj.address,
                        birthDate = ViewModel.Obj.birthDate,
                        telephone = ViewModel.Obj.telephone
                    });
                    if(res2 != null)
                    {
                        ViewModel.Obj = res2.data;

                        MessageQueue.Enqueue("Berhasil Mengubah Data Pembeli Pada Keranjang");
                    }
                    else
                    {
                        MessageQueue.Enqueue("Berhasil Mengubah Hewan Pada Keranjang, Gagal Mengubah Data Pembeli Pada Keranjang");

                    }
                }
                else
                {
                    ViewModel.Obj = serviceCart.data;

                    Address.Text = serviceCart.data.animal.user.address;
                    Telephone.Text = serviceCart.data.animal.user.telephone;
                    BirthDate.SelectedDate = serviceCart.data.animal.user.birthDate;
                    Name.Text = serviceCart.data.animal.user.name;

                    MessageQueue.Enqueue("Berhasil Mengubah Hewan Pada Keranjang");
                }
            }
            else
            {
                MessageQueue.Enqueue("Gagal Mengubah Item");
            }
            ViewModel.IsLoading = false;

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


    public class ServiceTransactionCartWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServiceCart obj;
        private List<AnimalType> animalTypes;
        private List<AnimalSize> animalSizes;
        private List<Service> services;
        private List<Supplier> suppliers;

        private Boolean isLoading = false;
        public List<DetailServiceTransaction> detailList;
        public List<Animal> animals;


        public double total;
        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public ServiceCart Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public List<AnimalType> AnimalTypes { get => animalTypes; set { animalTypes = value; Onpropertychanged(); } }
        public List<AnimalSize> AnimalSizes { get => animalSizes; set { animalSizes = value; Onpropertychanged(); } }
        public List<Service> Services { get => services; set { services = value; Onpropertychanged(); } }
        public List<DetailServiceTransaction> DetailList { get => detailList; set { detailList = value; Onpropertychanged(); } }
        public List<Animal> Animals { get => animals; set { animals = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
