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
    public partial class AddServiceTransactionTotalItemDialog : Window, TransactionServiceContract.View
    {
        AddServiceTransactionTotalItemDialogViewModel ViewModel;
        TransactionServicePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        long procurementId;
        Boolean editMode = false;
        public AddServiceTransactionTotalItemDialog(ServicePrice servicePrice, long def, Boolean isEdit, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;

            if (servicePrice == null)
            {
                ViewModel = new AddServiceTransactionTotalItemDialogViewModel()
                {
                    Obj = new ServicePrice(),
                    TotalItem = def,
                };
            }
            else
            {

                ViewModel = new AddServiceTransactionTotalItemDialogViewModel()
                {
                    Obj = servicePrice,
                    TotalItem = def,
                };
                editMode = isEdit;
            }

            DataContext = ViewModel;

            new TransactionServicePresenter(this);

        }

        public void SetPresenter(TransactionServicePresenter presenter)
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
                BaseResponse<ServiceCart> animalSize = await Presenter.EditService(ViewModel.Obj.id, 
                    ViewModel.TotalItem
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
                BaseResponse<ServiceCart> animalSize = await Presenter.AddService(ViewModel.Obj.id,
                    ViewModel.TotalItem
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
    public class AddServiceTransactionTotalItemDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServicePrice obj;

        private long totalItem = 1;

        private Boolean isLoading = false;


        public ServicePrice Obj { get => obj; set { obj = value; Onpropertychanged(); } }
    public long TotalItem { get => totalItem; set { totalItem = value; Onpropertychanged(); } }
    public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
