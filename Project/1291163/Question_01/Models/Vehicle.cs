using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models.Constraints;

namespace Question_01.Models
{
    public abstract class Vehicle
    {
        protected Vehicle()
        {

        }
        protected Vehicle(string model, int yearMake, int noOfGear, int cc, VehicleType vehicleType)
        {
            Model = model;
            YearMake = yearMake;
            NoOfGear = noOfGear;
            CC = cc;
            VehicleType = vehicleType;
        }
        public string Model { get; set; }
        public int YearMake { get; set; }
        public int NoOfGear { get; set; }
        public int CC { get; set; }
        public VehicleType VehicleType { get; set; }
        public abstract string Details();
    }
}
