using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_01.Models
{
    public interface IExteriorDesign
    {
        void AddExteriorDesign(params string[] designs);
        string GetExteriorDesign();
    }
}
