using Kouvee_Pet_Shop.models;
using MaterialDesignThemes.Wpf;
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
using System.Windows.Shapes;

namespace Kouvee_Pet_Shop.views
{
    /// <summary>
    /// Interaction logic for ServicePaymentFormWindow.xaml
    /// </summary>
    public partial class ServicePaymentFormWindow : Window
    {
        private ServiceTransaction serviceTransaction;
        private SnackbarMessageQueue messageQueue;

        public ServicePaymentFormWindow()
        {
            InitializeComponent();
        }

        public ServicePaymentFormWindow(ServiceTransaction serviceTransaction, SnackbarMessageQueue messageQueue)
        {
            this.serviceTransaction = serviceTransaction;
            this.messageQueue = messageQueue;
        }
    }
}
