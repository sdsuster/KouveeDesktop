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
    /// Interaction logic for ProcurementFormWindow.xaml
    /// </summary>
    public partial class EditMemberFormWindow : Window, MemberContract.View
    {
       
        MasterEditMemberFormViewModel ViewModel;
        MemberPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public EditMemberFormWindow(User member, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            if (member == null)
            {
                ViewModel = new MasterEditMemberFormViewModel()
                {
                    Obj = new User()
                };
            }
            else
            {
                User clone = new User()
                {
                    id = member.id,
                    role = member.role,
                };

                ViewModel = new MasterEditMemberFormViewModel()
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
            string[] Roles = { "Chasier", "Owner", "Customer Service" };
            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Role tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                string[] roles = { "Chasier", "Owner", "Customer Service" };
                BaseResponse<User> role = await Presenter.Update(ViewModel.Obj.id, new UserRequest()
                {
                    role = ViewModel.Obj.role == null ? 0 : ViewModel.Obj.role.id,

                }
                );
                if (role != null)
                {
                    this.DialogResult = true;
                }
                else
                {
                    MessageQueue.Enqueue("Gagal Mengubah Item");
                }
            }

            ViewModel.IsLoading = false;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class MasterEditMemberFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private User obj;

        private List<Role> roles;

        private Boolean isLoading = false;


        public User Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public List<Role> Roles { get => roles; set { roles = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        
        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
