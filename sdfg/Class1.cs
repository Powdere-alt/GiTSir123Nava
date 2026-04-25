using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sdfg
{
    internal class Class1
    {
        public class ParkingVehicle
        {
            public string PlateNumber { get; set; }
            public string VehicleType { get; set; }
            public int HoursParked { get; set; }
            public int SlotNumber { get; set; }
            public string DiscountType { get; set; }

            public ParkingVehicle(string plate, string type, int hours, int slot, string discount)
            {
                PlateNumber = plate;
                VehicleType = type;
                HoursParked = hours;
                SlotNumber = slot;
                DiscountType = discount;
            }

            public double GetHourlyRate()
            {
                if (VehicleType == "Car") return 50.0;
                if (VehicleType == "Motorcycle") return 30.0;
                if (VehicleType == "Van") return 70.0;
                return 0;
            }

            public double GetDiscountRate()
            {
                if (DiscountType == "Student") return 0.10;
                if (DiscountType == "Senior") return 0.20;
                if (DiscountType == "Disabled") return 0.30;
                return 0;
            }

            public double ComputeTotal()
            {
                double baseFee = GetHourlyRate() * HoursParked;
                double overtime = HoursParked > 8 ? (HoursParked - 8) * 25.0 : 0;
                double subtotal = baseFee + overtime + 20;
                double discount = subtotal * GetDiscountRate();
                return subtotal - discount;
            }

            public string GenerateReceipt()
            {
                double baseFee = GetHourlyRate() * HoursParked;
                double overtime = HoursParked > 8 ? (HoursParked - 8) * 25.0 : 0;
                double subtotal = baseFee + overtime + 20;
                double discount = subtotal * GetDiscountRate();
                double total = subtotal - discount;

                string r = "================================\n" +
                           "      SMART PARKING SYSTEM      \n" +
                           "--------------------------------\n" +
                           $"  Plate   : {PlateNumber}\n" +
                           $"  Type    : {VehicleType}\n" +
                           $"  Slot    : {SlotNumber}\n" +
                           $"  Hours   : {HoursParked} hr(s)\n" +
                           "--------------------------------\n" +
                           $"  Rate    : PHP {GetHourlyRate()}hr\n" +
                           $"  Base    : PHP {baseFee}\n" +
                           (overtime > 0 ? $"  Overtime: PHP {overtime}\n" : "") +
                           $"  Service : PHP 20.00\n" +
                           (discount > 0 ? $"  Discount ({DiscountType} {GetDiscountRate() * 100}%): -PHP {discount}\n" : "") +
                           "--------------------------------\n" +
                           $"  TOTAL   : PHP {total}\n" +
                           "================================\n";
                return r;
            }
        }
    }
}