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
    /// Interaction logic for StaffFormWindow.xaml
    /// </summary>
    public partial class StaffFormWindow : Window, StaffContract.View
    {
        MasterStaffFormViewModel ViewModel;
        StaffPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public StaffFormWindow(Staff staff, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (staff == null)
            {
                ViewModel = new MasterStaffFormViewModel()
                {
                    Obj = new Staff()
                };
            }
            else
            {
                Staff clone = new Staff()
                {
                    id = staff.id,
                    name = staff.name,
                    telephone = staff.telephone,
                    address = staff.address,
                };

                ViewModel = new MasterStaffFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new StaffPresenter(this);

        }

        public void SetPresenter(StaffPresenter presenter)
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
                BaseResponse<Staff> staff = await Presenter.Update(ViewModel.Obj.id, new StaffRequest()
                {
                    name = ViewModel.Obj.name,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address
                }
                );
                if (staff != null)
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
                BaseResponse<Staff> staff = await Presenter.Store(new StaffRequest()
                {
                    name = ViewModel.Obj.name,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address
                }
                );
                if (staff != null)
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
    public class MasterStaffFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Staff obj;

        private Boolean isLoading = false;


        public Staff Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
