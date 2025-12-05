using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.ValueObjects
{
    public class FullName :ValueObject
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        private FullName()
        {

        }

        private FullName(string firstName, string lastName)
        {
            if(string.IsNullOrWhiteSpace(firstName) || firstName.Length < 2)
            {
                throw new ArgumentException("نام وارد شده نامعتبر است");
            }

            if (string.IsNullOrWhiteSpace(lastName) || lastName.Length < 2)
            {
                throw new ArgumentException("نام خانوادگی وارد شده نامعتبر است");
            }
            FirstName = firstName;
            LastName = lastName;
        }

        public static FullName Create(string firstName,string lastNmae)
        {
            return new FullName(firstName,lastNmae);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }
    }
}
