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
    public partial class AnimalTypeFormWindow : Window, AnimalTypeContract.View
    {
        MasterAnimalTypeFormViewModel ViewModel;
        AnimalTypePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AnimalTypeFormWindow(AnimalType animalType, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if(animalType == null)
            {
                ViewModel = new MasterAnimalTypeFormViewModel()
                {
                    Obj = new AnimalType()
                };
            }
            else
            {
                AnimalType clone = new AnimalType()
                {
                    id = animalType.id,
                    name = animalType.name,
                };

                ViewModel = new MasterAnimalTypeFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new AnimalTypePresenter(this);

        }

        public void SetPresenter(AnimalTypePresenter presenter)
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
                BaseResponse<AnimalType> animalType = await Presenter.Update(ViewModel.Obj.id, new AnimalTypeRequest()
                    {
                        name = ViewModel.Obj.name
                    }
                );
                if(animalType != null)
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
                BaseResponse<AnimalType> animalType = await Presenter.Store(new AnimalTypeRequest()
                {
                    name = ViewModel.Obj.name
                }
                );
                if (animalType != null)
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
    public class MasterAnimalTypeFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private AnimalType obj;

        private Boolean isLoading = false;


        public AnimalType Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
