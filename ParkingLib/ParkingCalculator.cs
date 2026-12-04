using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ParkingLib
{
    public class InvalidTimeException : Exception
    {
        public InvalidTimeException()
            : base("Time-Out must be later than Time-In.")
        {
        }
    }
    public delegate double FeeCalculatorDelegate(int hours, string vehicle);
    public delegate int HoursCalculatorDelegate(DateTime timeIn, DateTime timeOut);
    public delegate void TimeValidatorDelegate(DateTime timeIn, DateTime timeOut);
    public class ParkingCalculator
    {
        public void ValidateTime(DateTime timeIn, DateTime timeOut)
        {
            if (timeOut <= timeIn)
            {
                throw new InvalidTimeException();
            }
        }
        public int CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;

            int hours = (int)Math.Ceiling(duration.TotalHours);

            return hours;
        }
        int uniqueID = 7;

        public double CalculateFee(int hours, string vehicle)
        {
            double baseFee = 30 + uniqueID;

            int extraHours = hours - 3;

            if (extraHours < 0)
            {
                extraHours = 0;
            }

            double fee = baseFee + (extraHours * 10);

            return fee;
        }

    }
}
