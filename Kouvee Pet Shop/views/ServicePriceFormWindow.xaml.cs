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
    /// Interaction logic for AnimalTypeFormWindow.xaml
    /// </summary>
    public partial class ServicePriceFormWindow : Window, ServicePriceContract.View
    {
        MasterServicePriceFormViewModel ViewModel;
        ServicePricePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ServicePriceFormWindow(ServicePrice servicePrice, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if(servicePrice == null)
            {
                ViewModel = new MasterServicePriceFormViewModel()
                {
                    Obj = new ServicePrice()
                };
            }
            else
            {
                ServicePrice clone = new ServicePrice()
                {
                    id = servicePrice.id,
                    price = servicePrice.price,
                };

                ViewModel = new MasterServicePriceFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new ServicePricePresenter(this);

        }

        public void SetPresenter(ServicePricePresenter presenter)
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
                BaseResponse<ServicePrice> servicePrice = await Presenter.Update(ViewModel.Obj.id, new ServicePriceRequest()
                    {
                        price = ViewModel.Obj.price
                    }
                );
                if(servicePrice != null)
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
                BaseResponse<ServicePrice> servicePrice = await Presenter.Store(new ServicePriceRequest()
                {
                    price = ViewModel.Obj.price
                }
                );
                if (servicePrice != null)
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
    public class MasterServicePriceFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServicePrice obj;

        private Boolean isLoading = false;


        public ServicePrice Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
