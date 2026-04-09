using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models.Constraints;

namespace Question_01.Models
{
    public class FourWheeler : Vehicle, IInteriorDesign
    {
        private readonly List<string> inDesigns = new List<string>();
        public FourWheeler()
        {

        }
        public FourWheeler(string model, int yearMake, int noOfGear, int cc, VehicleType vehicleType, int noOfSeat, string stearingSystem) : base(model, yearMake, noOfGear, cc, vehicleType)
        {
            NoOfSeat = noOfSeat;
            StearingSystem = stearingSystem;
        }
        public int NoOfSeat { get; set; }

        public string StearingSystem { get; set; }
        public void AddInteriorDesign(params string[] design)
        {
            this.inDesigns.AddRange(design);
        }

        public override string Details()
        {
            return $"Model :{Model},Engine Capacity :{CC}cc,Year Make :{YearMake}\n,Number Of Seat :{NoOfSeat}seats,Stearing System :{StearingSystem}";
        }

        public string GetInteriorDesign()
        {
            return string.Join(", ", this.inDesigns);
        }
    }
}
