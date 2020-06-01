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
    /// Interaction logic for MasterProductUS.xaml
    /// </summary>
    public partial class MasterStockProductUS : UserControl, ProductContract.View, IOnAction
    {
        ProductPresenter Presenter;
        MasterStockProductViewModel ViewModel = new MasterStockProductViewModel();

        public MasterStockProductUS()
        {
            InitializeComponent();
            this.DataContext = ViewModel;
            new ProductPresenter(this);
        }

        public void Search(String s)
        {
            ViewModel.Keyword = s;
            LoadAsync();
        }

        public void SetPresenter(ProductPresenter presenter)
        {
            this.Presenter = presenter;

            LoadAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<Product>> response = await this.Presenter.LoadMinimum(ViewModel.Keyword);
            if (response != null)
            {
                ViewModel.List = response.data;
                ViewModel.IsLoading = false;
            }

        }

        
        
            //AnimalFormWindow mainWindow = new AnimalFormWindow(animal, ViewModel.MessageQueue);
            //if (mainWindow.ShowDialog() == true)
            //{
            //    mainWindow.Close();
            //    ViewModel.MessageQueue.Enqueue("Berhasil Mengubah Item");
            //    LoadAsync();
            //}

        
       

        public void Add()
        {
            throw new NotImplementedException();
        }
    }
    public class MasterStockProductViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Product> list;
        private String keyword = "";

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();


        public List<Product> List { get => list; set { list = value; Onpropertychanged(); } }
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public String Keyword { get => keyword; set { keyword = value; } }

        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
