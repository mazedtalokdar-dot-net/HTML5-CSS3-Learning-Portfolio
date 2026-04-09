using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question_01.Models;
using Question_01.Models.Constraints;

namespace Question_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car c = new Car("Noha",2006,4,1250,VehicleType.Family,9,4,"Menual");
           
            VehicleDetailsImplimentation<Car> cr = new VehicleDetailsImplimentation<Car>();
            c.AddInteriorDesign("Music System", "Gps");
            Console.WriteLine(cr.GetDetail<Car>(c));
            Console.WriteLine(c.GetInteriorDesign());
            Console.WriteLine();

            Motorcycle m=new Motorcycle("RX100",1996,4,100,VehicleType.Personal,40,"kick","oil","no","yes",40,35);
            GeniricDetailsImplimantation<Motorcycle> motor = new GeniricDetailsImplimantation<Motorcycle>();
            m.AddExteriorDesign("good lookin", "Light Wight");
            Console.WriteLine(motor.GetDetail<Motorcycle>(m));
            Console.WriteLine(m.GetExteriorDesign());
            Console.WriteLine();


            Console.ReadKey();
        }
    }
}
