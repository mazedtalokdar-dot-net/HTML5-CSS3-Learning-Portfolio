using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models.Constraints;

namespace Question_01.Models
{
    public class TwoWheeler : Vehicle, IExteriorDesign
    {
        private readonly List<string> exDesigns = new List<string>();
        public TwoWheeler()
        {

        }
        public TwoWheeler(string model, int yearMake, int noOfGear, int cc, VehicleType vehicleType, double milage, string startingMethod, string cooling) : base(model, yearMake, noOfGear, cc, vehicleType)
        {
            Milage = milage;
            StartingMethod = startingMethod;
            Cooling = cooling;
        }
        public double Milage { get; set; }
        public string StartingMethod { get; set; }
        public string Cooling { get; set; }

        public void AddExteriorDesign(params string[] designs)
        {
            this.exDesigns.AddRange(designs);
        }

        public override string Details()
        {
            return $"Model :{Model},Engine Capacity :{CC}cc,Year Make :{YearMake}\n,Mileage :{Milage}kmpl, Starting Method :{StartingMethod}";
        }

        public string GetExteriorDesign()
        {
            return string.Join(", ", this.exDesigns);
        }
    }
}
