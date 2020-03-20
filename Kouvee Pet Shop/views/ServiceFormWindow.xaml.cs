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
    /// Interaction logic for ServiceFormWindow.xaml
    /// </summary>
    public partial class ServiceFormWindow : Window, ServiceContract.View
    {
        MasterServiceFormViewModel ViewModel;
        ServicePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ServiceFormWindow(Service service, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (service == null)
            {
                ViewModel = new MasterServiceFormViewModel()
                {
                    Obj = new Service()
                };
            }
            else
            {
                Service clone = new Service()
                {
                    id = service.id,
                    name = service.name,
                };

                ViewModel = new MasterServiceFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new ServicePresenter(this);

        }

        public void SetPresenter(ServicePresenter presenter)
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
                BaseResponse<Service> service = await Presenter.Update(ViewModel.Obj.id, new ServiceRequest()
                {
                    name = ViewModel.Obj.name
                }
                );
                if (service != null)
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
                BaseResponse<Service> service = await Presenter.Store(new ServiceRequest()
                {
                    name = ViewModel.Obj.name
                }
                );
                if (service != null)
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
    public class MasterServiceFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Service obj;

        private Boolean isLoading = false;


        public Service Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
