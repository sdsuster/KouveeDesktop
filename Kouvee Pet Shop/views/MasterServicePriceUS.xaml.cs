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
    /// Interaction logic for MasterServicePriceUS.xaml
    /// </summary>
    public partial class MasterServicePriceUS : UserControl, ServicePriceContract.View
    {
        ServicePricePresenter Presenter;
        MasterServicePriceViewModel ViewModel = new MasterServicePriceViewModel();

        public MasterServicePriceUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new ServicePricePresenter(this);
        }

        //public void Add()
        //{
          //  ServicePriceFormWindow mainWindow = new ServicePriceFormWindow(null, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
             //   ViewModel.MessageQueue.Enqueue("Berhasil Menambah Item");
               /// LoadAsync();
            //}
       // }

        public void Search(String s)
        {
            ViewModel.Keyword = s;
            LoadAsync();
        }

        public void SetPresenter(ServicePricePresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<ServicePrice>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {
                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

       // private void OnEdit(object sender, MouseButtonEventArgs e)
     //   {
         //   ServicePrice serviceprice = (ServicePrice)((FrameworkElement)e.Source).DataContext;

           // ServicePriceFormWindow mainWindow = new ServicePriceFormWindow(serviceprice, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
           // {
                //mainWindow.Close();
             //   ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
               // LoadAsync();
            //}

 //       }
        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            ServicePrice serviceprice = (ServicePrice)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", serviceprice.service),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(serviceprice);
            }
            //AnimalFormWindow mainWindow = new AnimalFormWindow(animal, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        }
        private async Task onDeleteAsync(ServicePrice serviceprice)
        {

            ViewModel.IsLoading = true;
            var obj = Presenter.Delete(serviceprice.id);
            if (obj != null)
            {
                ViewModel.List.Remove(serviceprice);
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
    public class MasterServicePriceViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<ServicePrice> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<ServicePrice> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
