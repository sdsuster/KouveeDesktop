using Kouvee_Pet_Shop.api.sample;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.presenters;
using Kouvee_Pet_Shop.models;
using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Runtime.CompilerServices;
using System.ComponentModel;
using Kouvee_Pet_Shop.views;

namespace Kouvee_Pet_Shop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, AuthContract.View
    {
        AuthContract.Presenter Presenter;

        ViewModel ViewModel = new ViewModel();
        public MainWindow()
        {
            InitializeComponent();
            //(new SampleService()).aAsync();

            //new SamplePresenter(this);
            new AuthPresenter(this);
            this.DataContext = ViewModel;
        }

        public void SetPresenter(AuthPresenter Presenter)
        {
            this.Presenter = Presenter;
        }

        private void Login(object sender, RoutedEventArgs e)
        {
            UserRequest user = new UserRequest
            {
                username = ViewModel.Username,
                password = passwordTB.Password
            };
            ViewModel.IsLoading = true;
            LoginAsync(user);


        }
        private async Task LoginAsync(UserRequest req)
        {
            BaseResponse<User> res = await Presenter.Login(req);
            if (res != null)
            {
                if(res.data.role.cashier || res.data.role.customerService || res.data.role.owner)
                {
                    ViewModel.IsLoading = false;
                    new Dashboard().Show();
                    this.Close();
                }
                else
                {
                    ViewModel.IsLoading = false;
                    AuthPresenter.Logout();
                }
            }
            else
            {
                ViewModel.IsLoading = false;
            }

        }
        private void Register(object sender, RoutedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        public void LoggedIn()
        {
            RefreshAsync();
        }
        public async Task RefreshAsync()
        {
            ViewModel.IsLoading = true;
            BaseResponse<User> res = await Presenter.Refresh();
            if (res != null)
            {
                ViewModel.IsLoading = false;
                new Dashboard().Show();
                Close();
            }
            else
            {
                ViewModel.IsLoading = false;
            }
        }
    }

    class ViewModel: INotifyPropertyChanged
    {

        private Boolean loading;
        public event PropertyChangedEventHandler PropertyChanged;
        public String Username { get; set; }
        public Boolean IsLoading { get { return loading; } set {loading=value; OnPropertyChanged(); } }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
