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
    /// Interaction logic for MemberFormWindow.xaml
    /// </summary>
    public partial class MemberFormWindow : Window, MemberContract.View
    {
        MasterMemberFormViewModel ViewModel;
        MemberPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public MemberFormWindow(User member, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (member == null)
            {
                ViewModel = new MasterMemberFormViewModel()
                {
                    Obj = new User()
                };
            }
            else
            {
                User clone = new User()
                {
                    id = member.id,
                    name = member.name,
                    email = member.email,
                    username = member.username,
                   telephone = member.telephone,
                    address = member.address,
                    verified = member.verified,
                };

                ViewModel = new MasterMemberFormViewModel()
                {
                    Obj = clone
                };
                editMode = true;
            }

            DataContext = ViewModel;

            new MemberPresenter(this);

        }

        public void SetPresenter(MemberPresenter presenter)
        {
            this.Presenter = presenter;

           
        }
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (UserComboBox.SelectedItem == null)
            {
                MessageBox.Show("Jenis hewan tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                BaseResponse<User> member = await Presenter.Update(ViewModel.Obj.id, new UserRequest()
                {
                    
                
                    email = ViewModel.Obj.email,
                    username = ViewModel.Obj.username,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address,

               
                }
                );
                if (member != null)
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
                BaseResponse<User> member = await Presenter.Store(new UserRequest()
                {

                    email = ViewModel.Obj.email,
                    username = ViewModel.Obj.username,
                    telephone = ViewModel.Obj.telephone,
                    address = ViewModel.Obj.address,

                }
                );
                if (member != null)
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

    public class MasterMemberFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private User obj;

        private List<User>users;

        private Boolean isLoading = false;


        public User Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<User> Users { get => users; set { users = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
