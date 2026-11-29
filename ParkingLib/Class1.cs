using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ParkingLib
{
    public class Class1
    {
        public int CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;

            int hours = (int)Math.Ceiling(duration.TotalHours);

            return hours;
        }

        public double CalculateFee(int hours, string vehicle)
        {
            double rate = 0;

            if (vehicle == "Car")
                rate = 20;
            else if (vehicle == "Motorcycle")
                rate = 10;
            else if (vehicle == "Van")
                rate = 30;

            double fee = hours * rate;

            return fee;
        }
    }
}
