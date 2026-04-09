using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_01.Models
{
    public interface IVehicleDetail<T>
    {
        string GetDetail<T1>(T1 obj) where T1 :Vehicle;
    }
}
