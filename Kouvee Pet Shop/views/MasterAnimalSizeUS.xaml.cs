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
    /// Interaction logic for MasterAnimalSizeUS.xaml
    /// </summary>
    public partial class MasterAnimalSizeUS : UserControl, AnimalSizeContract.View, IOnAction
    {
        AnimalSizePresenter Presenter;
        MasterAnimalSizeViewModel ViewModel = new MasterAnimalSizeViewModel();

        public MasterAnimalSizeUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new AnimalSizePresenter(this);
        }

        public void Add()
        {
            AnimalSizeFormWindow mainWindow = new AnimalSizeFormWindow(null, ViewModel.MessageQueue);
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

        public void SetPresenter(AnimalSizePresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<AnimalSize>> response = await this.Presenter.LoadData(ViewModel.Keyword);
            if (response != null)
            {
                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

        private void OnEdit(object sender, MouseButtonEventArgs e)
        {
            AnimalSize animalSize = (AnimalSize)((FrameworkElement)e.Source).DataContext;

            AnimalSizeFormWindow mainWindow = new AnimalSizeFormWindow(animalSize, ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
                LoadAsync();
            }

        }
        private void OnDelete(object sender, MouseButtonEventArgs e)
        {
            AnimalSize animalSize = (AnimalSize)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0}", animalSize.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                onDeleteAsync(animalSize);
            }
            //AnimalSizeFormWindow mainWindow = new AnimalSizeFormWindow(animalSize, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        }
        private async Task onDeleteAsync(AnimalSize animalSize)
        {

            ViewModel.IsLoading = true;
            var obj = Presenter.Delete(animalSize.id);
            if (obj != null)
            {
                ViewModel.List.Remove(animalSize);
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
    public class MasterAnimalSizeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<AnimalSize> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<AnimalSize> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
