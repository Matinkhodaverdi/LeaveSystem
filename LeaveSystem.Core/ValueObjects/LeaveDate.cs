using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.ValueObjects
{
    public class LeaveDate : ValueObject
    {
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        private LeaveDate()
        {

        }

        private LeaveDate(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد");
            }
            if (startDate < DateTime.Today)
            {
                throw new ArgumentException("در گذشته نمی‌توانید درخواست مرخصی بدهید");
            }

            StartDate = startDate;
            EndDate = endDate;

        }

        public static LeaveDate Create(DateTime startDate, DateTime endDate)
        {
            return new LeaveDate(startDate, endDate);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
           yield return StartDate;
            yield return EndDate;
        }
    }
}
