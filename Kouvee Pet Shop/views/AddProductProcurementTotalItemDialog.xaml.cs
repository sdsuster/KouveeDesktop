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
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.presenters;
using Kouvee_Pet_Shop.contracts;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using MaterialDesignThemes.Wpf;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for AnimalSizeFormWindow.xaml
    /// </summary>
    public partial class AddProductProcurementTotalItemDialog : Window, ProcurementContract.View
    {
        AddProductProcurementTotalItemDialogViewModel ViewModel;
        ProcurementPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        long procurementId;
        long detailProcurementId;
        Boolean editMode = false;
        public AddProductProcurementTotalItemDialog(long procurementId, long detailProcurementId, Product product, long def, Boolean isEdit, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            this.procurementId = procurementId;
            this.detailProcurementId = detailProcurementId;

            if (product == null)
            {
                ViewModel = new AddProductProcurementTotalItemDialogViewModel()
                {
                    Obj = new Product(),
                    TotalItem = def,
                };
            }
            else
            {

                ViewModel = new AddProductProcurementTotalItemDialogViewModel()
                {
                    Obj = product,
                    TotalItem = def,
                };
                editMode = isEdit;
            }

            DataContext = ViewModel;

            new ProcurementPresenter(this);

        }

        public void SetPresenter(ProcurementPresenter presenter)
        {
            this.Presenter = presenter;
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            if (Validation.GetHasError(TotalItem_))
            {
                System.Windows.MessageBox.Show("Total item tidak valid");
                return;
            }
            else if(ViewModel.TotalItem <= 0)
            {
                System.Windows.MessageBox.Show("Total item tidak boleh 0");
                return;
            }
            ViewModel.IsLoading = true;
            if (editMode)
            {
                BaseResponse<DetailProcurement> animalSize = await Presenter.UpdateItem(detailProcurementId, new DetailProcurementRequest()
                {
                    procurement = procurementId,
                    product = ViewModel.Obj.id,
                    totalItem = ViewModel.TotalItem

                }
                );
                if (animalSize != null)
                {
                    MessageQueue.Enqueue("Berhasil Mengubah Item");
                    this.DialogResult = true;
                }
                else
                {
                    MessageQueue.Enqueue("Gagal Mengubah Item");
                    this.DialogResult = true;
                }
            }
            else
            {
                BaseResponse<DetailProcurement> animalSize = await Presenter.AddItem(new DetailProcurementRequest()
                {
                    procurement = procurementId,
                    product = ViewModel.Obj.id,
                    totalItem = ViewModel.TotalItem
                }
                );
                if (animalSize != null)
                {
                    MessageQueue.Enqueue("Berhasil Menambah Item");
                    this.DialogResult = true;
                }
                else
                {
                    MessageQueue.Enqueue("Gagal Menambah Item");
                }

            }
            ViewModel.IsLoading = false;

        }
    }
    public class AddProductProcurementTotalItemDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Product obj;

        private long totalItem = 1;

        private Boolean isLoading = false;


        public Product Obj { get => obj; set { obj = value; Onpropertychanged(); } }
    public long TotalItem { get => totalItem; set { totalItem = value; Onpropertychanged(); } }
    public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
