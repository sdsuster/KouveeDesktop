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
    /// Interaction logic for MasterMemberUS.xaml
    /// </summary>
    public partial class MasterProcurementUS : UserControl, ProcurementContract.View, IOnAction
    {
        ProcurementPresenter Presenter;
        MasterProcurementViewModel ViewModel = new MasterProcurementViewModel();
        
        public MasterProcurementUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new ProcurementPresenter(this);
        }

        public void Add()
        {
            ProcurementFormWindow mainWindow = new ProcurementFormWindow(null, ViewModel.MessageQueue);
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

        public void SetPresenter(ProcurementPresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;



            BaseResponse<List<Procurement>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {

                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
                Table.Items.Refresh();
            }

        }

        private void OnEdit(object sender, MouseButtonEventArgs e)
        {
            Procurement procurement = (Procurement)((FrameworkElement)e.Source).DataContext;

            ProcurementEditFormWindow mainWindow = new ProcurementEditFormWindow(procurement, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }

        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            Procurement procurement = (Procurement)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", procurement.noPO),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No); ;
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(procurement);
            }
            //AnimalFormWindow mainWindow = new AnimalFormWindow(animal, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        }
        private async Task onDeleteAsync(Procurement procurement)
        {

            ViewModel.IsLoading = true;
            var obj = await Presenter.Delete(procurement.id);
            if (obj != null)
            {
                ViewModel.List.Remove(procurement);
                Table.Items.Refresh();
                ViewModel.MessageQueue.Enqueue("Berhasil Menghapus Item");

            }
            else
            {
                ViewModel.MessageQueue.Enqueue("Gagal Menghapus Item");
            }
            ViewModel.IsLoading = false;
        }
        private async Task setDoneAsync(Procurement procurement)
        {

            ViewModel.IsLoading = true;
            var obj = await Presenter.SetDone(procurement.id);
            if (obj != null)
            {
                LoadAsync();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");

            }
            else
            {
                ViewModel.MessageQueue.Enqueue("Gagal Mengubah Item");
                ViewModel.IsLoading = false;
            }
        }

        private void Done_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Procurement procurement = (Procurement)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin pemesanan telah datang? No PO: {0}", procurement.noPO),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No); ;
            if (result == MessageBoxResult.Yes)
            {
                setDoneAsync(procurement);
            }

        }
    }
    public class MasterProcurementViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Procurement> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<Procurement> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
