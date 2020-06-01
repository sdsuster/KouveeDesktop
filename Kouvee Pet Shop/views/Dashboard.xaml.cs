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
using Kouvee_Pet_Shop.api;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;


namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        DashboardViewModel ViewModel = new DashboardViewModel
        {
            User = SharedUser.User, 
            Title = "Master Jenis Hewan",
            CurrentUS = new MasterAnimalTypeUS()
        };

        public Dashboard()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            InitView();
        }

        private void InitView()
        {
            UserImage.Source = new BitmapImage(new Uri(Formatting.getServerImage(ViewModel.User.photoUrl)));
            MenuListView.UnselectAll();
            AnimalTypeMenu.IsSelected = true;
        }

        private void ListViewItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ListViewItem item = (ListViewItem)sender;
            if (!item.IsSelected)
            {
                MenuListView.UnselectAll();
                item.IsSelected = true;


                switch (item.Name)
                {
                    case "SupplierMenu":
                    {
                        ViewModel.Title = "Master Supplier";
                        ViewModel.CurrentUS = new MasterSupplierUS();
                        break;
                    }
                    case "ProductMenu":
                    {
                        ViewModel.Title = "Master Produk";
                        ViewModel.CurrentUS = new MasterProductUS();
                        break;
                    }
                    case "StockProductMenu":
                        {
                            ViewModel.Title = "Produk Hampir Habis";
                            ViewModel.CurrentUS = new MasterStockProductUS();
                            break;
                        }
                    case "ServiceMenu":
                    {
                        ViewModel.Title = "Master Layanan";
                        ViewModel.CurrentUS = new MasterServiceUS();
                        break;
                    }
                    case "ServicePriceMenu":
                    {
                        ViewModel.Title = "Master Harga Layanan";
                        ViewModel.CurrentUS = new MasterServicePriceUS();
                        break;
                    }
                    case "MemberMenu":
                    {
                        ViewModel.Title = "Master Customer";
                        ViewModel.CurrentUS = new MasterMemberUS();
                        break;
                    }
                   case "StaffMenu":
                    {
                        ViewModel.Title = "Master Pegawai";
                        ViewModel.CurrentUS = new MasterStaffUS();
                        break;
                    }
                    case "AnimalMenu":
                    {
                        ViewModel.Title = "Master Hewan";
                        ViewModel.CurrentUS = new MasterAnimalUS();
                        break;
                    }
                    case "AnimalTypeMenu":
                    {
                        ViewModel.Title = "Master Jenis Hewan";
                        ViewModel.CurrentUS = new MasterAnimalTypeUS();
                        break;
                    }
                    case "AnimalSizeMenu":
                    {
                        ViewModel.Title = "Master Ukuran Hewan";
                        ViewModel.CurrentUS = new MasterAnimalSizeUS();
                        break;
                    }
                    case "ProcurementMenu":
                    {
                        ViewModel.Title = "Master Pengadaan Produk";
                        ViewModel.CurrentUS = new MasterProcurementUS();
                        break;
                    }
                    case "ProductTransactionMenu":
                    {
                        ViewModel.Title = "Transaksi Produk";
                        ViewModel.CurrentUS = new ProductTransactionUS();
                        break;
                    }
                    case "ProductTransactionViewMenu":
                    {
                        ViewModel.Title = "Daftar Transaksi Produk";
                        ViewModel.CurrentUS = new ProductTransactionViewUS();
                        break;
                    }
                    case "ServiceTransactionMenu":
                    {
                        ViewModel.Title = "Transaksi Layanan";
                        ViewModel.CurrentUS = new ServiceTransactionUS();
                        break;
                    }
                    case "ServiceTransactionViewMenu":
                    {
                        ViewModel.Title = "Daftar Transaksi Layanan";
                        ViewModel.CurrentUS = new ServiceTransactionViewUS();
                        break;
                    }
                    case "ProductPaymentMenu":
                    {
                        ViewModel.Title = "Pembayaran Produk";
                        ViewModel.CurrentUS = new ProductPaymentUS();
                        break;
                    }
                    case "Logout":
                    {
                        AuthService.Logout();
                        new MainWindow().Show();
                        this.Close();
                        break;
                    }
                    case "ChangePassword":
                        {
                            ViewModel.Title = "Ganti Password";
                            ViewModel.CurrentUS = new ChangePassword();
                            break;
                        }
                }
            }
            else
            {
            }
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            ((IOnAction)ViewModel.CurrentUS).Add();
        }

        private void OnSearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                ((IOnAction)ViewModel.CurrentUS).Search(((TextBox)sender).Text);
            }
        }
    }

    class DashboardViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Boolean loading;
        private User user;
        private UserControl currentUS;
        private String title;

        public User User { get { return user; } set { user = value; OnPropertyChanged(); } }
        public String Title { get { return title; } set { title = value; OnPropertyChanged(); } }
        public Boolean IsLoading { get { return loading; } set { loading = value; OnPropertyChanged(); } }

        public UserControl CurrentUS { get { return currentUS; } set { currentUS = value; OnPropertyChanged(); } }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
