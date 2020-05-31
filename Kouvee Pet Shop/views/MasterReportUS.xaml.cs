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
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.presenters;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.utils;
using MaterialDesignThemes.Wpf;
using System.Windows.Controls;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for MasterReportUS.xaml
    /// </summary>
    public partial class MasterReportUS : UserControl, IOnAction
    {
        ReportPresenter Presenter;
        MasterReportViewModel ViewModel;
        Boolean editMode = false;
        public MasterReportUS()
        {
            InitializeComponent();
            ViewModel = new MasterReportViewModel();
            this.DataContext = ViewModel;
            Presenter = new ReportPresenter(this);
            
        
        }
        public void Add()
        {
            ReportFormWindow mainWindow = new ReportFormWindow(ViewModel.MessageQueue);
            if (mainWindow.ShowDialog() == true)
            {
                ViewModel.MessageQueue.Enqueue("Berhasil Menambah Item");
                LoadAsync();
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            SubmitAsync(); 
            
        }
        private void Service_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            ServiceAsync();
        }
        private void Tahunan_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            TahunanAsync();
        }
        private void Bulanan_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            BulananAsync();
        }

        private void PengadaanBulanan_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            PengadaanBulananAsync();
        }
        private void PengadaanTahunan_Click(object sender, RoutedEventArgs e)
        {
            //if (SupplierComboBox.SelectedItem == null)
            //{
            //    MessageBox.Show("Supplier tidak boleh kosong");
            //    return;
            //}
            PengadaanTahunanAsync();
        }
        private async Task LoadAsync()
        {
            ViewModel.IsLoading = true;
        }

        private void setReportDate(Nullable<DateTime> dateTime)
        {
            ReportDate.SelectedDate = dateTime;
            ReportDate.Text = ViewModel.reportDate.ToString();
        }
        private void ReportDateCloseUp(object sender, RoutedEventArgs e)
        {
            ViewModel.reportDate = ((DatePicker)sender).SelectedDate;
            
        }

        private async Task SubmitAsync()
        {
            ViewModel.IsLoading = true;
            if(editMode)
            {
                String path = await Presenter.GetReportPopularProduct(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportPopularProduct(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            


        }

        private async Task ServiceAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                String path = await Presenter.GetReportPopularService(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportPopularService(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }



        }

        private async Task TahunanAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                String path = await Presenter.GetReportYearIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportYearIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }



        }

        private async Task BulananAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                String path = await Presenter.GetReportMonthlyIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportMonthlyIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }



        }

        private async Task PengadaanBulananAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                String path = await Presenter.GetReportProcurementMonthIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportProcurementMonthIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }



        }

        private async Task PengadaanTahunanAsync()
        {
            ViewModel.IsLoading = true;
            if (editMode)
            {
                String path = await Presenter.GetReportProcurementYearIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    DateTime? reportDate = ViewModel.ReportDate;
                    System.Diagnostics.Process.Start(path);
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil melakukan konfirmasi, namun gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }
            else
            {
                String path = await Presenter.GetReportProcurementYearIncome(ViewModel.ReportDate);
                if (path != null)
                {
                    ViewModel.MessageQueue.Enqueue("Berhasil mencetak dokumen, disimpah pada : " + path);
                    ViewModel.IsLoading = false;
                    try
                    {
                        DateTime? reportDate = ViewModel.ReportDate;
                        System.Diagnostics.Process.Start(path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else
                {
                    ViewModel.MessageQueue.Enqueue("Gagal mencetak dokumen");
                    ViewModel.IsLoading = false;
                }
            }



        }



        public void Search(string s)
        {
            throw new NotImplementedException();
        }
    }
    public class MasterReportViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        

        private Boolean isLoading = false;
        SnackbarMessageQueue messageQueue = new SnackbarMessageQueue();
        public Nullable<DateTime> reportDate;


        public SnackbarMessageQueue MessageQueue { get => messageQueue; set { messageQueue = value; Onpropertychanged(); } }
        public Boolean IsLoading { get => isLoading; set { isLoading = value; Onpropertychanged(); } }
        public Nullable<DateTime> ReportDate { get => reportDate; set { reportDate = value; Onpropertychanged(); } }
        
        public void Onpropertychanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
