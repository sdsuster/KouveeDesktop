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
    public partial class AnimalSizeFormWindow : Window, AnimalSizeContract.View
    {
        MasterAnimalSizeFormViewModel ViewModel;
        AnimalSizePresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public AnimalSizeFormWindow(AnimalSize animalSize, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (animalSize == null)
            {
                ViewModel = new MasterAnimalSizeFormViewModel()
                {
                    Obj = new AnimalSize()
                };
            }
            else
            {
                AnimalSize clone = new AnimalSize()
                {
                    id = animalSize.id,
                    name = animalSize.name,
                };

                ViewModel = new MasterAnimalSizeFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new AnimalSizePresenter(this);

        }

        public void SetPresenter(AnimalSizePresenter presenter)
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
                BaseResponse<AnimalSize> animalSize = await Presenter.Update(ViewModel.Obj.id, new AnimalSizeRequest()
                {
                    name = ViewModel.Obj.name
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
                BaseResponse<AnimalSize> animalSize = await Presenter.Store(new AnimalSizeRequest()
                {
                    name = ViewModel.Obj.name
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
    }
    public class MasterAnimalSizeFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private AnimalSize obj;

        private Boolean isLoading = false;


        public AnimalSize Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
