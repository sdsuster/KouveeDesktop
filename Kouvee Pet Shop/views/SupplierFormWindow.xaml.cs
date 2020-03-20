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
    /// Interaction logic for SupplierFormWindow.xaml
    /// </summary>
    public partial class SupplierFormWindow : Window, SupplierContract.View
    {
        MasterSupplierFormViewModel ViewModel;
        SupplierPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public SupplierFormWindow(Supplier supplier, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (supplier == null)
            {
                ViewModel = new MasterSupplierFormViewModel()
                {
                    Obj = new Supplier()
                };
            }
            else
            {
                Supplier clone = new Supplier()
                {
                    id = supplier.id,
                    name = supplier.name,
                    telephone = supplier.telephone,
                    address = supplier.address,
                };

                ViewModel = new MasterSupplierFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new SupplierPresenter(this);

        }

        public void SetPresenter(SupplierPresenter presenter)
        {
            this.Presenter = presenter;
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                BaseResponse<Supplier> supplier = await Presenter.Update(ViewModel.Obj.id, new SupplierRequest()
                {
                    name = ViewModel.Obj.name,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address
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
                BaseResponse<Supplier> supplier = await Presenter.Store(new SupplierRequest()
                {
                    name = ViewModel.Obj.name,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address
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
    }
    public class MasterSupplierFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Supplier obj;

        private Boolean isLoading = false;


        public Supplier Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
