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
    /// Interaction logic for ProductFormWindow.xaml
    /// </summary>
    public partial class ProductFormWindow : Window, ProductContract.View
    {
        MasterProductFormViewModel ViewModel;
        ProductPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ProductFormWindow(Product product, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (product == null)
            {
                ViewModel = new MasterProductFormViewModel()
                {
                    Obj = new Product()
                };
            }
            else
            {
                Product clone = new Product()
                {
                    id = product.id,
                    name = product.name,
                    supplier = product.supplier,
                    price = product.price,
                    stock = product.stock,
                    unit = product.unit
                };

                ViewModel = new MasterProductFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new ProductPresenter(this);

        }

        public void SetPresenter(ProductPresenter presenter)
        {
            this.Presenter = presenter;

            loadProductList();
        }

        private async Task loadProductList()
        {
            BaseResponse<List<Supplier>> res = await Presenter.LoadSupplier();
            if (res != null)
            {
                ViewModel.Suppliers = res.data;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Supplier tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                BaseResponse<Product> supplier = await Presenter.Update(ViewModel.Obj.id, new ProductRequest()
                {
                    name = ViewModel.Obj.name,
                    price = ViewModel.Obj.price,
                    minimum = ViewModel.Obj.minimum,
                    unit = ViewModel.Obj.unit,
                    supplier = ViewModel.Obj.supplier == null ? 0 : ViewModel.Obj.supplier.id,

                }
                );
                if (supplier != null)
                {
                    this.DialogResult = true;
                }
                else
                {
                    MessageQueue.Enqueue("Gagal Mengubah Item");
                }
            }
            else
            {
                BaseResponse<Product> supplier = await Presenter.Store(new ProductRequest()
                {
                    name = ViewModel.Obj.name,
                    price = ViewModel.Obj.price,
                    minimum = ViewModel.Obj.minimum,
                    unit = ViewModel.Obj.unit,
                    supplier = ViewModel.Obj.supplier == null ? 0 : ViewModel.Obj.supplier.id,
                }
                );
                if (supplier != null)
                {
                    this.DialogResult = true;
                }
                else
                {
                    MessageQueue.Enqueue("Gagal Menambah Item");
                }

            }
            ViewModel.IsLoading = false;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class MasterProductFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Product obj;

        private List<Supplier> suppliers;

        private Boolean isLoading = false;


        public Product Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
