using System;
using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Validations
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public FutureDateAttribute()
        {
            // Default error message.
            ErrorMessage = "train departure date and arrival date must be greater than today";
        }

        public override bool IsValid(object value)
        {
            if (value == null)
                return false;
                
            if (DateTime.TryParse(value.ToString(), out DateTime dt))
            {
                // Compare only the Date parts.
                if (dt.Date > DateTime.Now.Date)
                    return true;
            }
            return false;
        }
    }
}
