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
using System.Windows.Forms;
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
    public partial class ReportFormWindow : Window
    {
        MasterReportFormViewModel ViewModel;
        ReportPresenter Presenter;
        SnackbarMessageQueue MessageQueue;
        Boolean editMode = false;
        public ReportFormWindow(SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();


            this.MessageQueue = messageQueue;
            
         

            DataContext = ViewModel;

            

        }

       
        public void SetPresenter(ReportPresenter presenter)
        {
            this.Presenter = presenter;

            ViewModel.IsLoading = true;
            
        }

        private void setReportDate(Nullable<DateTime> dateTime)
        {
            ReportDate.SelectedDate = dateTime;
            
        }
        
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string[] Reports = { "Cashier", "Owner", "Customer Service" };
            if (ReportComboBox.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Role tidak boleh kosong");
                return;
            }
            SubmitAsync();
        }
        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                
            }

        }

 
    }


    public class MasterReportFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Supplier> suppliers;

        private Boolean isLoading = false;

        public double total;

        private string[] reports = { "Cashier", "Owner", "Customer Service" };
        private string selectedReport = "";




        public double Total { get => total; set { total = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public string[] Reports { get => reports; set { reports = value; Onpropertychanged(); } }
        public string SelectedReport { get => selectedReport; set { selectedReport = value; Onpropertychanged(); } }
        protected void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
