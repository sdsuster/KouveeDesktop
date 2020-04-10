using Kouvee_Pet_Shop.api;
using Kouvee_Pet_Shop.models;
using MaterialDesignThemes.Wpf;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ChangePassword.xaml
    /// </summary>
    public partial class ChangePassword : UserControl
    {
        private UserService UserService = new UserService();
        public ChangePasswordViewModel ViewModel;
        public ChangePassword()
        {
            InitializeComponent();
            this.ViewModel = new ChangePasswordViewModel()
            {
                Obj = new Password()
            };
            this.DataContext = ViewModel;

        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if(ViewModel.Obj.newPass.Length<6 || ViewModel.Obj.newPass.Length > 20)
            {
                MessageBox.Show("Password Baru harus lebih dari sama dengan 6 karakter dan kurang dari 20");
            }
            else if (!ViewModel.Obj.newPass.Equals(ViewModel.Obj.confirmPass))
            {

                MessageBox.Show("Konfirmasi Password Baru tidak sesuai");
            }
            else
            {
                SubmitAsync();
            }
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;

            BaseResponse<Boolean> res = await UserService.ChangePassword(ViewModel.Obj);

            if(res == null || res.data == false)
            {
                ViewModel.MessageQueue.Enqueue("Gagal mengubah password, password lama tidak cocok");
                ViewModel.IsLoading = false;
            }
            else
            {
                ViewModel.MessageQueue.Enqueue("Berhasil mengubah password");
                ViewModel.IsLoading = false;
            }


        }
    }
    public class ChangePasswordViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Password obj;

        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();
        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }


        private Boolean isLoading = false;


        public Password Obj { get => obj; set { obj = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }

        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
