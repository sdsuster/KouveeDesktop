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
    public partial class ProcurementEditFormWindow : Window, ProcurementContract.View
    {
        MasterProcurementEditFormViewModel ViewModel;
        ProcurementPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ProcurementEditFormWindow(Procurement procurement, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (procurement == null)
            {
                ViewModel = new MasterProcurementEditFormViewModel()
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

                ViewModel = new MasterProcurementEditFormViewModel()
                {
                    Obj = clone
                };
                if (clone.noPO == null || clone.noPO.Equals(""))
                {
                    editMode = true;
                }
            }

            DataContext = ViewModel;

            new ProcurementPresenter(this);

        }

        public void SetPresenter(ProcurementPresenter presenter)
        {
            this.Presenter = presenter;

            ViewModel.IsLoading = true;
            loadProcurementList();
        }

        private async Task loadProcurementList()
        {
            ViewModel.IsLoading = true;
            BaseResponse<Procurement> res = await Presenter.Get(ViewModel.Obj.id);
            if (res != null)
            {
                ViewModel.Obj.detailProcurementList = res.data.detailProcurementList;
                ViewModel.Obj.CalcSubtotal();
                Table.ItemsSource = null;
                Table.ItemsSource = ViewModel.Obj.detailProcurementList;
                ViewModel.IsLoading = false;
                if(res.data.detailProcurementList.Count == 0)
                {
                    Submit.IsEnabled = false;
                }
                else
                {
                    Submit.IsEnabled = true;
                }

                if (res.data.noPO == null || res.data.noPO == "")
                {
                    AddItem.IsEnabled = true;
                    ViewModel.total = res.data.total;
                    
                }
                else
                {
                    AddItem.IsEnabled = false;
                    ViewModel.Total = 0;
                    foreach (DetailProcurement detailProcurement in ViewModel.Obj.detailProcurementList)
                    {
                        ViewModel.Total += detailProcurement.subTotal;
                    }
                }
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (ViewModel.Obj.noPO == null || ViewModel.Obj.noPO == "")
            {
                BaseResponse<Procurement> res = await Presenter.Confirm(ViewModel.Obj.id);
                if (res != null)
                {
                    String path = await Presenter.GetReport(ViewModel.Obj.id);
                    if (path != null)
                    {
                        this.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                        ViewModel.IsLoading = false;
                        System.Diagnostics.Process.Start(path);
                    }
                    else
                    {
                        this.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                        ViewModel.IsLoading = false;
                    }

                }
                else
                {
                    this.MessageQueue.Enqueue("Gagal melakukan konfirmasi");

                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReport(ViewModel.Obj.id);
                if (path != null)
                {
                    this.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        System.Diagnostics.Process.Start(path);
                    }catch(Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    this.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }

        }


        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            AddProductProcurementDialog mainWindow = new AddProductProcurementDialog(ViewModel.Obj, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                //mainWindow.Close();
                //this.MessageQueue.Enqueue("Berhasil Mengubah Item");
                loadProcurementList();
            }
            else
            {
                loadProcurementList();
            }
        }


        private void Edit_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

            DetailProcurement detailProcurement = (DetailProcurement)((FrameworkElement)e.Source).DataContext;

            AddProductProcurementTotalItemDialog mainWindow = new AddProductProcurementTotalItemDialog(ViewModel.Obj.id,detailProcurement.id, detailProcurement.product, detailProcurement.totalItem, true, this.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                loadProcurementList();
            }
            else
            {
                loadProcurementList();
            }
        }

        private void Delete_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            DetailProcurement detailProcurement = (DetailProcurement)((FrameworkElement)e.Source).DataContext;
            MessageBoxResult result = MessageBox.Show(String.Format("Apakah Anda yakin ingin menghapus {0} dari transaksi", detailProcurement.product.name),
                    "Konfirmasi",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);
            if (result == MessageBoxResult.Yes)
            {
                DeleteAsync(detailProcurement);
            }
        }
        private async Task DeleteAsync(DetailProcurement detailProcurement)
        {
            ViewModel.IsLoading = true;
            BaseResponse<DetailProcurement> res = await Presenter.DeleteItem(detailProcurement.id);
            if (res != null)
            {
                MessageQueue.Enqueue("Berhasil Menghapus Item");
                loadProcurementList();
                ViewModel.IsLoading = false;
            }
            else
            {
                MessageQueue.Enqueue("Gagal Menghapus Item");
                ViewModel.IsLoading = false;
            }
        }
    }


    public class MasterProcurementEditFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Procurement obj;

        private List<Supplier> suppliers;

        private Boolean isLoading = false;
        public List<DetailProcurement> detailList;
        public double total;



        public Procurement Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Supplier> Suppliers { get => suppliers; set { suppliers = value; Onpropertychanged(); } }
        public List<DetailProcurement> DetailList { get => detailList; set { detailList = value; Onpropertychanged(); } }
        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
