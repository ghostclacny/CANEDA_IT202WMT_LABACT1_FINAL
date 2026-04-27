using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CANEDA_IT202WMT_LABACT1_FINAL
{
    internal class Parking_Reservation
    {
        public string PlateNumber;
        public string VehicleType;
        public double HoursParked;
        public string AssignedSlot;
        public double ServiceCharge = 20.00;
        public Parking_Reservation(string plateNumber, double hoursParked, string assignedSlot, string vehicleType)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            AssignedSlot = assignedSlot;
        }

        public double CalculateStandardFee()
        {
            double rate = 0;

            if (VehicleType == "Car")
            {
                rate = 50;
            }
            else if (VehicleType == "Motorcycle")
            {
                rate = 30;
            }
            else if (VehicleType == "Van")
            {
                rate = 70;
            }

            return rate * HoursParked;
        }

        public double CalculateTotalAmount()
        {
            return CalculateStandardFee() + ServiceCharge;
        }

        public double CalculateOvertimeFee()
        {
            if (HoursParked > 8)
            {
                double overtimeHours = HoursParked - 8;
                return overtimeHours * 15;
            }
            return 0;
        }

        public double CalculateDiscount(double currentTotal, string discountType)
        {
            if (discountType == "Senior Citizen")
            {
                return currentTotal * 0.20;
            }
            else if (discountType == "Employee")
            {
                return currentTotal * 0.10;
            }

            return 0;
        }

        public double CalculateFinalTotal(string discountType)
        {
            double standard = CalculateStandardFee();
            double overtime = CalculateOvertimeFee();
            double subtotal = standard + ServiceCharge + overtime;

            double discount = CalculateDiscount(subtotal, discountType);
            return subtotal - discount;
        }
    }
}
