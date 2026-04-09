using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models.Constraints;

namespace Question_01.Models
{
    public sealed class Motorcycle : TwoWheeler
    {
        public Motorcycle()
        {

        }
        public Motorcycle(string model, int yearMake, int noOfGear, int cc, VehicleType vehicleType, double milage, string startingMethod, string cooling, string frontBreak, string rearBreak,int maxpower,int maxTorque) : base(model, yearMake, noOfGear, cc, vehicleType, milage, startingMethod, cooling)
        {
            FrontBreak = frontBreak;
            RearBreak = rearBreak;
            MaxPower = maxpower;
            MaxTorque = maxTorque;
        }
        public string FrontBreak { get; set; }
        public string RearBreak { get; set; }
        public int MaxPower { get; set; }
        public int MaxTorque { get; set; }

        public override string Details()
        {
            return $"{base.Details()}\nMax Power {MaxPower}bph, Max Torque {MaxTorque}nm, Front Break {FrontBreak}, Rear Break {RearBreak}";
        }
    }
}
