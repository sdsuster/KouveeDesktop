using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;


namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ProductFormWindow.xaml
    /// </summary>
    public partial class AddProductTransactionDialog : Window, ProductContract.View
    {
        AddProductTransactionDialogViewModel ViewModel;
        ProductPresenter Presenter;
        TransactionProductPresenter TransactionProductPresenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AddProductTransactionDialog(ProductCart productTransaction, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (productTransaction == null)
            {
                ViewModel = new AddProductTransactionDialogViewModel()
                {
                    Obj = new ProductCart()
                };
            }
            else
            {
                ViewModel = new AddProductTransactionDialogViewModel()
                {
                    Obj = productTransaction
                };
                editMode = true;
            }

            DataContext = ViewModel;
            TransactionProductPresenter = new TransactionProductPresenter(null);

            new ProductPresenter(this);

        }

        public void SetPresenter(ProductPresenter presenter)
        {
            this.Presenter = presenter;

            loadProductList();
        }

        private async Task loadProductList()
        {
            ViewModel.IsLoading = true;
            BaseResponse<List<Product>> res = await Presenter.LoadData("");
            if (res != null)
            {
                ViewModel.Products = res.data;

                ViewModel.IsLoading = false;
            }
            else
            {

                ViewModel.IsLoading = false;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {

            //if (ViewModel.picBuf.Equals("") && !editMode)
            //{
            //    MessageBox.Show("Gambar tidak boleh kosong");
            //    return;
            //}
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {

            
        }

        private void AddItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            Product product = (Product)((FrameworkElement)e.Source).DataContext;

            AddProductTransactionTotalItemDialog mainWindow = new AddProductTransactionTotalItemDialog(product, 1, false, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
                //LoadAsync();
                //loadProductList();
            }
            else
            {

            }
        }
    }

    public class AddProductTransactionDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ProductCart obj;

        List<Product> products = new List<Product>();

        private Boolean isLoading = false;

        public string picBuf = "";


        public ProductCart Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Product> Products { get => products; set { products = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
