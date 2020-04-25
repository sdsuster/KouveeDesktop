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
    public partial class ProcurementFormWindow : Window, ProcurementContract.View
    {
        MasterProcurementFormViewModel ViewModel;
        ProcurementPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ProcurementFormWindow(Procurement procurement, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (procurement == null)
            {
                ViewModel = new MasterProcurementFormViewModel()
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

                ViewModel = new MasterProcurementFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new ProcurementPresenter(this);

        }

        public void SetPresenter(ProcurementPresenter presenter)
        {
            this.Presenter = presenter;

            loadProcurementList();
        }

        private async Task loadProcurementList()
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
                BaseResponse<Procurement> supplier = await Presenter.Update(ViewModel.Obj.id, new ProcurementRequest()
                {
                 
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
                BaseResponse<Procurement> supplier = await Presenter.Store(new ProcurementRequest()
                {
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

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class MasterProcurementFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Procurement obj;

        private List<Supplier> suppliers;

        private Boolean isLoading = false;


        public Procurement Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
