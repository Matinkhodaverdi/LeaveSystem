using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.ValueObjects
{
    public class PersonnelCode : ValueObject
    {
        public string Value { get; private set; }
        private PersonnelCode()
        {

        }

        private PersonnelCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException("کد پرسنلی الزامی است");
            if (value.Length != 6) throw new ArgumentException("کد پرسنلی باید 6 رقمی باشد");
            if (!value.All(char.IsDigit)) throw new ArgumentException("کد پرسنلی فقط باید شامل اعداد باشد");

            
            Value = value;
        }

        public static PersonnelCode Create(string value)
        {
            return new PersonnelCode(value);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
           yield return Value;
        }
    }
}
