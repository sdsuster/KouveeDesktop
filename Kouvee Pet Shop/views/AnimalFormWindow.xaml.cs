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
    /// Interaction logic for AnimalFormWindow.xaml
    /// </summary>
    public partial class AnimalFormWindow : Window, AnimalContract.View
    {
        MasterAnimalFormViewModel ViewModel;
        AnimalPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AnimalFormWindow(Animal animal, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (animal == null)
            {
                ViewModel = new MasterAnimalFormViewModel()
                {
                    Obj = new Animal()
                };
            }
            else
            {
                Animal clone = new Animal()
                {
                    id = animal.id,
                    name = animal.name,
                    type = animal.type,
                    size = animal.size,
                    birthDate = animal.birthDate,
                    user = animal.user
                };

                ViewModel = new MasterAnimalFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
                setBirthDate(animal.birthDate);
            }

            DataContext = ViewModel;

            new AnimalPresenter(this);

        }

        public void SetPresenter(AnimalPresenter presenter)
        {
            this.Presenter = presenter;

            loadAnimalList();
        }

        private async Task loadAnimalList()
        {
            BaseResponse<List<AnimalType>> res = await Presenter.LoadAnimalType();
            if (res != null)
            {
                ViewModel.AnimalTypes = res.data;
                if (editMode)
                {
                    foreach (AnimalType s in res.data)
                    {
                        if (s.id == ViewModel.Obj.type.id)
                        {
                            AnimalTypeComboBox.SelectedItem = s;
                        }
                    }
                }
            }
            BaseResponse<List<AnimalSize>> ress = await Presenter.LoadAnimalSize();
            if (res != null)
            {
                ViewModel.AnimalSizes = ress.data;
                if (editMode)
                {
                    foreach (AnimalSize s in ress.data)
                    {
                        if (s.id == ViewModel.Obj.size.id)
                        {
                            AnimalSizeComboBox.SelectedItem = s;
                        }
                    }
                }
            }
            BaseResponse<List<User>> resss = await Presenter.LoadUser();
            if (res != null)
            {
                ViewModel.Users = resss.data;
                if (editMode)
                {
                    foreach (User s in resss.data)
                    {
                        if (s.id == ViewModel.Obj.user.id)
                        {
                            UserComboBox.SelectedItem = s;
                        }
                    }
                }
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Jenis hewan tidak boleh kosong");
                return;
            }
            else if (AnimalSizeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Ukuran hewan tidak boleh kosong");
                return;
            }
            else if (UserComboBox.SelectedItem == null)
            {
                MessageBox.Show("Pemilik hewan tidak boleh kosong");
                return;
            }
            else if (BirthDate.SelectedDate == null)
            {
                MessageBox.Show("Tanggal lahir hewan tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private void setBirthDate(Nullable<DateTime> dateTime)
        {
            BirthDate.SelectedDate = dateTime;
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                BaseResponse<Animal> animalSize = await Presenter.Update(ViewModel.Obj.id, new AnimalRequest()
                {
                    name = ViewModel.Obj.name,
                    type = ViewModel.Obj.type == null ? 0 : ViewModel.Obj.type.id,
                    size = ViewModel.Obj.size == null ? 0 : ViewModel.Obj.size.id,
                    user = ViewModel.Obj.user == null ? 0 : ViewModel.Obj.user.id,
                    birthDate = ViewModel.Obj.birthDate
                }
                );
                if (animalSize != null)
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
                BaseResponse<Animal> animalSize = await Presenter.Store(new AnimalRequest()
                {
                    name = ViewModel.Obj.name,
                    type = ViewModel.Obj.type == null ? 0 : ViewModel.Obj.type.id,
                    size = ViewModel.Obj.size == null ? 0 : ViewModel.Obj.size.id,
                    user = ViewModel.Obj.user == null ? 0 : ViewModel.Obj.user.id,
                    birthDate = ViewModel.Obj.birthDate
                }
                );
                if (animalSize != null)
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

        private void BirthDateCloseUp(object sender, RoutedEventArgs e)
        {
            ViewModel.Obj.birthDate = ((DatePicker)sender).SelectedDate;

        }
    }

    public class MasterAnimalFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Animal obj;

        private List<AnimalType> animalTypes;
        private List<AnimalSize> animalSizes;
        private List<User> users;

        private Boolean isLoading = false;


        public Animal Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<AnimalType> AnimalTypes { get => animalTypes; set { animalTypes = value; Onpropertychanged(); } }
        public List<AnimalSize> AnimalSizes { get => animalSizes; set { animalSizes = value; Onpropertychanged(); } }
        public List<User> Users { get => users; set { users = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
