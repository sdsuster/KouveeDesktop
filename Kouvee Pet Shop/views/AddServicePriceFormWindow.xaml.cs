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
    public partial class AddServicePriceFormWindow : Window, ServicePriceContract.View
    {
        MasterAddServicePriceFormViewModel ViewModel;
        ServicePricePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AddServicePriceFormWindow(ServicePrice servicePrice, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if(servicePrice == null)
            {
                ViewModel = new MasterAddServicePriceFormViewModel()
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
                    type = servicePrice.type,
                    size = servicePrice.size,
                    service = servicePrice.service
                };

                ViewModel = new MasterAddServicePriceFormViewModel()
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

            loadServiceList();


        }

        private async Task loadAnimaSizeList(long id, long id_type)
        {
            BaseResponse<List<AnimalSize>> res = await Presenter.LoadAnimalSize(id, id_type);
            if (res != null)
            {
                ViewModel.AnimalSizes = res.data;
            }
        }
        private async Task loadAnimalTypeList(long id)
        {
            BaseResponse<List<AnimalType>> res = await Presenter.LoadAnimalType(id);
            if (res != null)
            {
                ViewModel.AnimalTypes = res.data;
            }
        }
        private async Task loadServiceList()
        {
            BaseResponse<List<Service>> res = await Presenter.LoadService();
            if (res != null)
            {
                ViewModel.Services = res.data;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (ServiceComboBox.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Layanan tidak boleh kosong");
                return;
            }
            if (AnimalSizeComboBox.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Jenis hewan tidak boleh kosong");
                return;
            }
            if (AnimalTypeComboBox.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Ukuran hewan tidak boleh kosong");
                return;
            }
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
                    price = ViewModel.Obj.price,
                    size = ViewModel.Obj.size.id,
                    type = ViewModel.Obj.type.id,
                    service = ViewModel.Obj.service.id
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

        private void ServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel.Obj.service == null) return;

            loadAnimalTypeList(ViewModel.Obj.service.id);
            ViewModel.Obj.type = null;
            ViewModel.Obj.size = null;
            AnimalTypeComboBox.IsEnabled = true;
            AnimalSizeComboBox.IsEnabled = false;
            PriceTextBox.IsEnabled = false;
        }


        private void AnimalTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel.Obj.type == null) return;
            loadAnimaSizeList(ViewModel.Obj.service.id, ViewModel.Obj.type.id);
            ViewModel.Obj.size = null;
            AnimalSizeComboBox.IsEnabled = true;
            PriceTextBox.IsEnabled = false;
        }

        private void AnimalSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel.Obj.size == null) return;
            PriceTextBox.IsEnabled = true;

        }
    }
    public class MasterAddServicePriceFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ServicePrice obj;

        private List<AnimalSize> animalSizes;

        private List<AnimalType> animalTypes;

        private List<Service> services;

        private Boolean isLoading = false;


        public ServicePrice Obj { get => obj; set { obj = value; Onpropertychanged(); } }

        public List<AnimalSize> AnimalSizes { get => animalSizes; set { animalSizes = value; Onpropertychanged(); } }
        public List<AnimalType> AnimalTypes { get => animalTypes; set { animalTypes = value; Onpropertychanged(); } }
        public List<Service> Services { get => services; set { services = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
