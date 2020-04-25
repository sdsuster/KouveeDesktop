using Kouvee_Pet_Shop.models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Kouvee_Pet_Shop.utils
{
    class ProcurementSubtotalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(targetType.Equals(typeof(DetailProcurement)))
            {
                DetailProcurement d = (DetailProcurement)value;
                return d.totalItem * d.product.price;

            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
