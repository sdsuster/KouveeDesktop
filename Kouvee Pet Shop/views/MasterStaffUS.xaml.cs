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
    /// Interaction logic for MasterStaffUS.xaml
    /// </summary>
    public partial class MasterStaffUS : UserControl, StaffContract.View, IOnAction
    {
        StaffPresenter Presenter;
        MasterStaffViewModel ViewModel = new MasterStaffViewModel();

        public MasterStaffUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new StaffPresenter(this);
        }

        public void Add()
        {
            throw new NotImplementedException();
        }

        public void Search(String s)
        {
            ViewModel.Keyword = s;
            LoadAsync();
        }

        public void SetPresenter(StaffPresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<Staff>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {
                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

        private void OnEdit(object sender, MouseButtonEventArgs e)
        {
            Staff staff = (Staff)((FrameworkElement)e.Source).DataContext;

            StaffFormWindow mainwindow = new StaffFormWindow(staff, ViewModel.MessageQueue);
            if (mainwindow.ShowDialog() == true)
            {
                //mainwindow.close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }
        private void OnRole(object sender, MouseButtonEventArgs e)
        {
            Staff user = (Staff)((FrameworkElement)e.Source).DataContext;

            EditStaffFormWindow mainWindow = new EditStaffFormWindow(user, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Role");
                LoadAsync();
            }

        }
        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            Staff staff = (Staff)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", staff.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(staff);
            }
            //AnimalFormWindow mainWindow = new AnimalFormWindow(animal, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        }
        private async Task onDeleteAsync(Staff staff)
        {

            ViewModel.IsLoading = true;
            var obj = Presenter.Delete(staff.id);
            if (obj != null)
            {
                ViewModel.List.Remove(staff);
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
    public class MasterStaffViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Staff> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<Staff> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
