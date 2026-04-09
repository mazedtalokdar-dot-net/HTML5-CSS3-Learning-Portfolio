using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models.Constraints;

namespace Question_01.Models
{
    public sealed class Car : FourWheeler
    {
        public Car()
        {

        }
        public Car(string model, int yearMake, int noOfGear, int cc, VehicleType vehicleType, int noOfSeat, int noOfDoor, string stearingSystem) : base(model, yearMake, noOfGear, cc, vehicleType, noOfSeat, stearingSystem)
        {
            NoOfDoor = noOfDoor;
        }
        public int NoOfDoor { get; set; }
        public override string Details()
        {
            return $"{base.Details()},{NoOfDoor} doors";
        }
    }
}
