using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Kouvee_Pet_Shop.utils
{
    public class RangeValidator : ValidationRule
    {

        public int Min { get; set; }
        public int Max { get; set; }
        public bool CheckZeroValue { get; set; }

        public RangeValidator() { }

        public string GetErrorMessage(string fieldName, object fieldValue, object nullValue = null)
        {
            string errorMessage = string.Empty;
            int Value = 0;
            try
            {
                if(fieldValue != null)
                Value = ((String)fieldValue).Length;
            }
            catch (Exception e)
            {
                errorMessage = "Wrong Character - " ;
            }

            if ((Value < Min) || (Value > Max))
            {
                errorMessage = String.Format("Panjang karakter harus: {0} - {1}", Min, Max);
            }
            return errorMessage;
        }
        public string FieldName { get; set; }
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string error = GetErrorMessage(FieldName, value);
            if (!string.IsNullOrEmpty(error))
                return new ValidationResult(false, error);
            return ValidationResult.ValidResult;
        }

    }
}
