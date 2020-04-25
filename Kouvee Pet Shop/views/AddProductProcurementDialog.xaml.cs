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
    public partial class AddProductProcurementDialog : Window, ProductContract.View
    {
        AddProductProcurementDialogViewModel ViewModel;
        ProductPresenter Presenter;
        ProcurementPresenter ProcurementPresenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AddProductProcurementDialog(Procurement procurement, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (procurement == null)
            {
                ViewModel = new AddProductProcurementDialogViewModel()
                {
                    Obj = new Procurement()
                };
            }
            else
            {
                Procurement clone = new Procurement()
                {
                    id = procurement.id,
                    noPO = procurement.noPO,
                    total = procurement.total,
                    totalProduct = procurement.totalProduct,
                    supplier = procurement.supplier,
                };

                ViewModel = new AddProductProcurementDialogViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;
            ProcurementPresenter = new ProcurementPresenter(null);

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
            BaseResponse<List<Product>> res = await Presenter.LoadData(ViewModel.Obj.supplier);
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

            AddProductProcurementTotalItemDialog mainWindow = new AddProductProcurementTotalItemDialog(ViewModel.Obj.id, 0, product, 1, false, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
                //LoadAsync();
            }
        }
    }

    public class AddProductProcurementDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Procurement obj;

        List<Product> products = new List<Product>();

        private Boolean isLoading = false;

        public string picBuf = "";


        public Procurement Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Product> Products { get => products; set { products = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
